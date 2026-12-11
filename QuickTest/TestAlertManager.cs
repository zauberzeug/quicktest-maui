using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Internals;
using Microsoft.Maui.Controls.Platform;

namespace QuickTest
{
    /// <summary>
    /// Custom alert manager that intercepts alert, action sheet, and prompt requests
    /// using .NET MAUI 11's public IAlertManager API.
    /// </summary>
    internal class TestAlertManager : IAlertManager
    {
        readonly User user;

        public TestAlertManager(User user)
        {
            this.user = user;
        }

        public void Subscribe()
        {
        }

        public void Unsubscribe()
        {
        }

        public void RequestAlert(Page page, AlertArguments arguments)
        {
            user.RegisterPopup(new AlertPopup(arguments));
        }

        public void RequestActionSheet(Page page, ActionSheetArguments arguments)
        {
            user.RegisterPopup(new ActionSheetPopup(arguments));
        }

        public void RequestPrompt(Page page, PromptArguments arguments)
        {
            user.RegisterPopup(new PromptPopup(arguments));
        }
    }
}
