using System;
using System.IO;
using Microsoft.Win32;
using Windows.Data.Xml.Dom;
using Windows.UI.Notifications;

namespace ClipboardExtensionClean {
    internal static class BrandedNotification {
        private const string Sender = "ClipPlus.Desktop";
        internal static void Show() {
            try {
                string logo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ClipPlus.png");
                using (var key = Registry.CurrentUser.CreateSubKey(@"Software\Classes\AppUserModelId\" + Sender)) {
                    key.SetValue("DisplayName", "ClipPlus");
                    key.SetValue("IconUri", logo);
                    key.SetValue("IconBackgroundColor", "0");
                }
                var xml = new XmlDocument();
                xml.LoadXml("<toast><visual><binding template='ToastGeneric'><text>ClipPlus</text><text>새로고침 완료</text><image placement='appLogoOverride' src='' /></binding></visual></toast>");
                ((XmlElement)xml.GetElementsByTagName("image")[0]).SetAttribute("src", new Uri(logo).AbsoluteUri);
                ToastNotificationManager.CreateToastNotifier(Sender).Show(new ToastNotification(xml));
                Wire.Log("ClipPlus sender notification submitted");
            } catch(Exception error) { Wire.Log("ClipPlus notification error: " + error); }
        }
    }
}
