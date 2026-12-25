using Diagnostic.Domain.DSB;

namespace Diagnostic.DataAccess
{
    public interface IDashboard
    {
        IList<Widget> GetUserWidgets(int userId);
        bool VerifyWidget(Widget widget);
        int CreateWidget(Widget widget);
        bool RemoveWidget(int id);
        bool MoveWidget(int id, int userId, string direction);
        void ResetUserWidgets(int userId, string roleName);
    }
}
