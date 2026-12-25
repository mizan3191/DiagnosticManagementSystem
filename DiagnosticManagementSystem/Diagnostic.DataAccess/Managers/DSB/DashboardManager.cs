using Diagnostic.Domain.DSB;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace Diagnostic.DataAccess.Managers.DSB
{
    public class DashboardManager : BaseDataManager, IDashboard
    {
        public DashboardManager(DiagnosticDbConModel context) : base(context) { }

        public IList<Widget> GetUserWidgets(int userId)
        {
            try
            {
                return dbModel.DSB_Widgets
                    .AsNoTracking()
                    .Where(w => w.UserId == userId)
                    .OrderBy(w => w.WidgetOrder)
                    .ThenBy(w => w.Id)
                    .ToList();
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool VerifyWidget(Widget widget)
        {
            try
            {
                return dbModel.DSB_Widgets.AsNoTracking()
                    .Any(w => w.UserId == widget.UserId && w.WidgetComponentId == widget.WidgetComponentId);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public int CreateWidget(Widget widget)
        {
            try
            {
                int maxOrder = dbModel.DSB_Widgets
                    .Where(w => w.UserId == widget.UserId)
                    .Select(w => (int?)w.WidgetOrder)
                    .Max() ?? 0;

                widget.WidgetOrder = maxOrder + 1;
                widget.IsMyStuff = widget.WidgetComponentId.IsDoctorScoped();

                dbModel.DSB_Widgets.Add(widget);
                dbModel.SaveChanges();
                return widget.Id;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool RemoveWidget(int id)
        {
            try
            {
                var entity = dbModel.DSB_Widgets.FirstOrDefault(w => w.Id == id);
                if (entity == null) return false;

                int userId = entity.UserId;
                dbModel.DSB_Widgets.Remove(entity);
                dbModel.SaveChanges();

                NormalizeOrder(userId);
                return true;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool MoveWidget(int id, int userId, string direction)
        {
            try
            {
                var items = dbModel.DSB_Widgets
                    .Where(w => w.UserId == userId)
                    .OrderBy(w => w.WidgetOrder)
                    .ThenBy(w => w.Id)
                    .ToList();

                int idx = items.FindIndex(w => w.Id == id);
                if (idx < 0) return false;

                bool moveUp = string.Equals(direction, "up", StringComparison.OrdinalIgnoreCase);
                int swapIdx = moveUp ? idx - 1 : idx + 1;
                if (swapIdx < 0 || swapIdx >= items.Count) return false;

                var temp = items[idx];
                items[idx] = items[swapIdx];
                items[swapIdx] = temp;

                for (int i = 0; i < items.Count; i++)
                    items[i].WidgetOrder = i + 1;

                dbModel.SaveChanges();
                return true;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public void ResetUserWidgets(int userId, string roleName)
        {
            try
            {
                var existing = dbModel.DSB_Widgets.Where(w => w.UserId == userId).ToList();
                if (existing.Count > 0)
                    dbModel.DSB_Widgets.RemoveRange(existing);

                var defaults = WidgetExtensions.GetRoleDefaults(roleName);
                int order = 1;
                foreach (var (comp, type) in defaults)
                {
                    dbModel.DSB_Widgets.Add(new Widget
                    {
                        UserId = userId,
                        WidgetComponentId = comp,
                        WidgetType = type,
                        WidgetOrder = order++,
                        IsMyStuff = comp.IsDoctorScoped()
                    });
                }

                dbModel.SaveChanges();
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        private void NormalizeOrder(int userId)
        {
            var items = dbModel.DSB_Widgets
                .Where(w => w.UserId == userId)
                .OrderBy(w => w.WidgetOrder)
                .ThenBy(w => w.Id)
                .ToList();

            for (int i = 0; i < items.Count; i++)
                items[i].WidgetOrder = i + 1;

            dbModel.SaveChanges();
        }
    }
}
