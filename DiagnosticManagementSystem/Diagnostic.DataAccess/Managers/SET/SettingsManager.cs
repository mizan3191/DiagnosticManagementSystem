using Diagnostic.Domain.SET;
using System.Diagnostics;

namespace Diagnostic.DataAccess.Managers.SET
{
    public class SettingsManager : BaseDataManager, ISettings
    {
        public SettingsManager(DiagnosticDbConModel context) : base(context) { }

        #region CenterSettings

        public SET_CenterSettings GetCenterSettings()
        {
            try
            {
                SET_CenterSettings? settings = GetEntityFirstRowData<SET_CenterSettings>(x => x.Id == 1);
                if (settings == null)
                {
                    settings = new SET_CenterSettings { Id = 1, CenterName = "Diagnostic Center" };
                }
                return settings;
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        public bool SaveCenterSettings(SET_CenterSettings entity)
        {
            try
            {
                entity.Id = 1;
                var toBeArchived = FindEntity<SET_CenterSettings>(1);
                if (toBeArchived == null)
                {
                    AddUpdateEntity<SET_CenterSettings>(entity);
                    return true;
                }
                return UpdateAndArchiveEntity(entity, toBeArchived);
            }
            catch (Exception ex) { Debug.WriteLine(ex.ToString()); throw; }
        }

        #endregion CenterSettings
    }
}
