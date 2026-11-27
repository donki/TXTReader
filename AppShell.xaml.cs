using TXTReader.Services;

namespace TXTReader
{
    public partial class AppShell : Shell
    {
        private readonly LocalizationService _localizationService = LocalizationService.Instance;

        public AppShell()
        {
            InitializeComponent();

            _localizationService.LanguageChanged += OnLanguageChanged;
            UpdateMenuTexts();
        }

        /// <summary>
        /// Atras (Mobile 7): con el menu lateral abierto, lo cierra; con el lector (u otra pagina)
        /// apilado, lo desapila el Shell y vuelve a la principal; en Acerca de abierta desde el menu
        /// vuelve a Inicio; en la principal, la aplicacion se oculta sin cerrarse. Si el fichero lo
        /// mando otra app, vuelve a ella.
        /// </summary>
        protected override bool OnBackButtonPressed()
        {
            if (FlyoutIsPresented)
            {
                FlyoutIsPresented = false;
                return true;
            }

            // Solo desde el lector (apilado): si el fichero de la otra app no llego a abrirse o se
            // salio del lector por el menu, atras en Acerca de cerraba la app en vez de ir a Inicio
            // (visto en la tablet con las pruebas de interfaz, 2026-11-27).
            if (Navigation.NavigationStack.Count > 1 && AppPlatform.ReturnToCaller())
                return true;

            if (Navigation.ModalStack.Count > 0 || Navigation.NavigationStack.Count > 1)
                return base.OnBackButtonPressed();

            if (CurrentItem != HomeFlyoutItem)
            {
                CurrentItem = HomeFlyoutItem;
                return true;
            }

            AppPlatform.MoveTaskToBack();
            return true;
        }

        /// <summary>
        /// Las filas del menu llevan el AutomationId de su FlyoutItem (MenuHome, MenuAbout) para
        /// las pruebas de interfaz. AutomationId no admite enlace y solo se puede poner una vez.
        /// </summary>
        internal void OnMenuRowBindingContextChanged(object? sender, EventArgs e)
        {
            if (sender is VisualElement row && row.AutomationId is null
                && row.BindingContext is BaseShellItem { AutomationId: { Length: > 0 } id })
            {
                row.AutomationId = id;
            }
        }

        private void OnLanguageChanged(object? sender, EventArgs e) => UpdateMenuTexts();

        private void UpdateMenuTexts()
        {
            HomeFlyoutItem.Title = _localizationService.GetString("MenuHome");
            AboutFlyoutItem.Title = _localizationService.GetString("AboutTitle");
            VersionLabel.Text = $"v{AppPlatform.AppInfo.VersionString}";
        }
    }
}
