using Diagnostic.Domain.SET;

namespace Diagnostic.DataAccess
{
    public interface ISettings
    {
        #region CenterSettings
        SET_CenterSettings GetCenterSettings();
        bool SaveCenterSettings(SET_CenterSettings entity);
        #endregion CenterSettings
    }
}
