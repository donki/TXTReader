using System.Drawing;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Enums;
using OpenQA.Selenium.Interactions;

namespace TXTReader.UITests;

/// <summary>
/// Tanda minima de interfaz de General 8.7 para la app entera: arranque y pantalla principal, cada
/// entrada del menu, el boton de atras (Mobile 7), el idioma es/en desde Acerca de y la letra al
/// 145 %. Van en orden (T01, T02...) sobre la misma sesion y cada una parte de la pantalla principal.
/// </summary>
[Collection(UiCollection.Name)]
[TestCaseOrderer("TXTReader.UITests.ByNameOrderer", "TXTReader.UITests")]
public sealed class AppUiTests
{
    private readonly UiSession _s;

    public AppUiTests(UiSession session) => _s = session;

    [Fact]
    public void T01_Arranca_y_llega_a_la_pantalla_principal()
    {
        GoHome();
        // El rotulo de recientes solo sale con algun archivo en la lista (como en PDF Reader).
        _s.Require(UiSession.Id("SelectFile"), "el boton de abrir de la principal");
        _s.Require(UiSession.ScrollTo("MainAbout"), "el boton Acerca de de la principal");
        Assert.NotNull(_s.WaitFor(UiSession.Text(UiSession.T("AppName", "es")), 3));
        _s.Shot("app-01-principal");
    }

    [Fact]
    public void T02_El_menu_abre_cada_entrada()
    {
        GoHome();

        OpenMenu();
        Assert.NotNull(_s.WaitFor(UiSession.Id("MenuHome"), 2));
        Assert.StartsWith("v", _s.Require(UiSession.Id("MenuVersion"), "la version en el pie del menu").Text);
        _s.Shot("app-02-menu");
        _s.Require(UiSession.Id("MenuAbout"), "Acerca de en el menu").Click();
        _s.Require(UiSession.ScrollTo("LanguageEs"), "Acerca de", 10);
        Assert.Null(_s.WaitFor(UiSession.Id("MenuVersion"), 0.5)); // el menu se ha cerrado
        _s.Shot("app-02-acerca-de");

        OpenMenu();
        _s.Require(UiSession.Id("MenuHome"), "Inicio en el menu").Click();
        _s.Require(UiSession.Id("SelectFile"), "la principal desde el menu", 10);
        Assert.Null(_s.WaitFor(UiSession.Id("MenuVersion"), 0.5));
    }

    [Fact]
    public void T03_Atras_segun_Mobile_7()
    {
        GoHome();

        // Acerca de abierta desde el menu: atras vuelve a Inicio.
        OpenMenu();
        _s.Require(UiSession.Id("MenuAbout"), "Acerca de en el menu").Click();
        _s.Require(UiSession.ScrollTo("LanguageEs"), "Acerca de", 10);
        _s.Back();
        _s.Require(UiSession.Id("SelectFile"), "la principal tras atras desde Acerca de (menu)", 10);

        // Acerca de abierta con el boton de la principal (apilada): atras la desapila.
        _s.Require(UiSession.ScrollTo("MainAbout"), "el boton Acerca de").Click();
        _s.Require(UiSession.ScrollTo("LanguageEs"), "Acerca de apilada", 10);
        _s.Back();
        _s.Require(UiSession.Id("SelectFile"), "la principal tras atras desde Acerca de (boton)", 10);

        // Su boton «Volver» hace lo mismo.
        _s.Require(UiSession.ScrollTo("MainAbout"), "el boton Acerca de").Click();
        _s.Require(UiSession.ScrollTo("AboutBack"), "el boton Volver", 10).Click();
        _s.Require(UiSession.Id("SelectFile"), "la principal tras Volver", 10);

        // Con el menu abierto, atras solo lo cierra.
        OpenMenu();
        _s.Back();
        Assert.Null(_s.WaitFor(UiSession.Id("MenuVersion"), 1.5));
        Assert.NotNull(_s.WaitFor(UiSession.Id("SelectFile"), 3));

        // En la principal, atras oculta la app sin cerrarla.
        _s.Back();
        Thread.Sleep(1500);
        Assert.Equal(AppState.RunningInBackground, _s.State());
        _s.Driver.ActivateApp(UiSession.Package);
        _s.Require(UiSession.Id("SelectFile"), "la principal al volver", 10);
        _s.Shot("app-03-atras-vuelve");
    }

    [Fact]
    public void T04_Cambio_de_idioma_es_en_desde_Acerca_de()
    {
        try
        {
            foreach (var lang in new[] { "en", "es" })
            {
                GoHome();
                OpenMenu();
                _s.Require(UiSession.Id("MenuAbout"), "Acerca de en el menu").Click();
                _s.Require(UiSession.ScrollTo(lang == "es" ? "LanguageEs" : "LanguageEn"), $"el boton de {lang}", 10).Click();

                // Cambia en el momento, sin reiniciar: Acerca de, el menu y la principal.
                Assert.Equal(UiSession.T("LanguageTitle", lang),
                    _s.Require(UiSession.ScrollTo("LanguageTitle"), "el titulo de idioma").Text);
                Assert.NotNull(_s.WaitFor(UiSession.Text(UiSession.T("AboutTitle", lang)), 5));
                _s.Shot($"app-04-acerca-de-{lang}");

                OpenMenu();
                Assert.NotNull(_s.WaitFor(UiSession.Text(UiSession.T("MenuHome", lang)), 3));
                Assert.NotNull(_s.WaitFor(UiSession.Text(UiSession.T("AboutTitle", lang)), 1));
                _s.Shot($"app-04-menu-{lang}");
                _s.Require(UiSession.Id("MenuHome"), "Inicio en el menu").Click();

                Assert.Equal(UiSession.T("SelectFile", lang), _s.Require(UiSession.Id("SelectFile"), "la principal", 10).Text);
                // El rotulo va en mayusculas y solo sale si hay recientes.
                var recent = _s.WaitFor(UiSession.Id("RecentFilesTitle"), 2);
                if (recent != null)
                    Assert.Equal(UiSession.T("RecentFiles", lang).ToUpperInvariant(), recent.Text);

                // Se guarda: al volver a abrir la app sigue en ese idioma.
                _s.Restart();
                Assert.Equal(UiSession.T("SelectFile", lang), _s.Require(UiSession.Id("SelectFile"), "la principal tras reabrir", 20).Text);
            }
        }
        finally
        {
            // La app queda en castellano para las demas pruebas.
            EnsureSpanish();
        }
    }

    /// <summary>
    /// Con la letra al 145 % ningun texto de la principal, del menu ni de Acerca de se sale de la
    /// pantalla ni se ve menos que con la letra normal (misma regla que Task Manager: el
    /// rectangulo visible de cada texto, que Android recorta a lo que deja ver su contenedor).
    /// </summary>
    [Fact]
    public void T05_Letra_al_145_sin_textos_cortados()
    {
        GoHome();
        try
        {
            _s.SetFontScale("1.0");
            _s.Restart();
            _s.Require(UiSession.Id("SelectFile"), "la principal con la letra normal", 20);
            var normal = Measure("normal");

            _s.SetFontScale("1.45");
            _s.Restart();
            _s.Require(UiSession.Id("SelectFile"), "la principal con la letra grande", 20);
            var big = Measure("letra145");

            var screen = _s.Driver.Manage().Window.Size;
            var problems = new List<string>();
            var warnings = new List<string>();
            foreach (var (key, (b, inScroll)) in big)
            {
                if (b.Right > screen.Width + 1 || b.Bottom > screen.Height + 1 || b.Left < 0)
                {
                    problems.Add($"«{key}» se sale de la pantalla ({b}).");
                    continue;
                }

                if (!normal.TryGetValue(key, out var n) || n.Rect.Height == 0 || inScroll)
                {
                    continue;
                }

                var hRatio = (double)b.Height / n.Rect.Height;
                if (hRatio < 0.98)
                {
                    problems.Add($"«{key}» se ve menos que con la letra normal (alto x{hRatio:0.00}): lo recorta su contenedor.");
                }
                else if (hRatio < 1.2)
                {
                    warnings.Add($"«{key}» apenas crece en alto (x{hRatio:0.00}): su fila no le deja sitio.");
                }
            }

            File.WriteAllLines(Path.Combine(_s.ArtifactsDir, "app-05-letra145.txt"),
                big.Select(kv => $"{kv.Key}\t1.0={(normal.TryGetValue(kv.Key, out var n) ? n.Rect.ToString() : "-")}\t1.45={kv.Value.Rect}{(kv.Value.InScroll ? "\t(desplazable)" : "")}")
                   .Concat(["", "FALLOS:"]).Concat(problems)
                   .Concat(["", "AVISOS:"]).Concat(warnings));
            Assert.True(problems.Count == 0, string.Join(Environment.NewLine, problems));
        }
        finally
        {
            _s.SetFontScale(_s.OriginalFontScale);
            _s.Restart();
            _s.Require(UiSession.Id("SelectFile"), "la principal con la letra de antes", 20);
        }
    }

    // ------------------------------------------------------------------ pasos comunes

    /// <summary>Textos visibles de la principal, del menu y de Acerca de (arriba del todo).</summary>
    private Dictionary<string, (Rectangle Rect, bool InScroll)> Measure(string shot)
    {
        var result = new Dictionary<string, (Rectangle, bool)>();

        void Collect(string where)
        {
            var xml = System.Xml.Linq.XDocument.Parse(_s.Driver.PageSource);
            foreach (var node in xml.Descendants())
            {
                var text = (string?)node.Attribute("text");
                var bounds = (string?)node.Attribute("bounds");
                var cls = (string?)node.Attribute("class");
                if (cls is not ("android.widget.TextView" or "android.widget.Button")
                    || (string?)node.Attribute("package") != UiSession.Package
                    || string.IsNullOrWhiteSpace(text) || bounds is null || result.ContainsKey($"{where}: {text}"))
                {
                    continue;
                }

                var n = System.Text.RegularExpressions.Regex.Matches(bounds, @"\d+").Select(m => int.Parse(m.Value)).ToArray();
                var inScroll = node.Ancestors().Any(a => (string?)a.Attribute("scrollable") == "true");
                result[$"{where}: {text}"] = (Rectangle.FromLTRB(n[0], n[1], n[2], n[3]), inScroll);
            }
        }

        Collect("principal");
        _s.Shot($"app-05-{shot}-principal");
        OpenMenu();
        Collect("menu");
        _s.Shot($"app-05-{shot}-menu");
        _s.Require(UiSession.Id("MenuAbout"), "Acerca de en el menu").Click();
        _s.Require(UiSession.Id("AboutVersion"), "Acerca de", 10);
        Thread.Sleep(500);
        Collect("acerca");
        _s.Shot($"app-05-{shot}-acerca-de");
        _s.Back();
        _s.Require(UiSession.Id("SelectFile"), "la principal tras Acerca de", 10);
        return result;
    }

    /// <summary>Vuelve a la pantalla principal desde donde se este (tambien desde el lector).</summary>
    private void GoHome()
    {
        _s.LockPortrait();
        if (_s.State() != AppState.RunningInForeground)
        {
            _s.Driver.ActivateApp(UiSession.Package);
        }

        for (var i = 0; i < 4 && _s.WaitFor(UiSession.Id("SelectFile"), 3) is null; i++)
        {
            if (_s.WaitFor(UiSession.Id("MenuVersion"), 0.5) is not null)
            {
                _s.Require(UiSession.Id("MenuHome"), "Inicio en el menu").Click();
                continue;
            }

            _s.Back();
            if (_s.State() != AppState.RunningInForeground)
            {
                _s.Driver.ActivateApp(UiSession.Package);
            }
        }

        _s.Require(UiSession.Id("SelectFile"), "la pantalla principal", 15);
    }

    private void EnsureSpanish()
    {
        GoHome();
        if (_s.Require(UiSession.Id("SelectFile"), "la principal").Text == UiSession.T("SelectFile", "es"))
        {
            return;
        }

        OpenMenu();
        _s.Require(UiSession.Id("MenuAbout"), "Acerca de en el menu").Click();
        _s.Require(UiSession.ScrollTo("LanguageEs"), "el boton de castellano", 10).Click();
        GoHome();
    }

    /// <summary>
    /// Abre el menu lateral con el boton de la cabecera y, si no lo encuentra, deslizando desde el
    /// borde izquierdo.
    /// </summary>
    private void OpenMenu()
    {
        var toggle = _s.WaitFor(By.XPath(
            "//*[@content-desc='Open navigation drawer' or @content-desc='Abrir panel lateral de navegación' or @content-desc='Abrir panel de navegación' or @content-desc='Abrir el panel de navegación']"), 2)
            ?? _s.WaitFor(By.XPath("//android.view.ViewGroup/android.widget.ImageButton[1]"), 1);
        if (toggle is not null)
        {
            toggle.Click();
        }
        else
        {
            var size = _s.Driver.Manage().Window.Size;
            var finger = new PointerInputDevice(PointerKind.Touch);
            var swipe = new ActionSequence(finger);
            swipe.AddAction(finger.CreatePointerMove(CoordinateOrigin.Viewport, 2, size.Height / 2, TimeSpan.Zero));
            swipe.AddAction(finger.CreatePointerDown(MouseButton.Left));
            swipe.AddAction(finger.CreatePointerMove(CoordinateOrigin.Viewport, size.Width * 2 / 3, size.Height / 2, TimeSpan.FromMilliseconds(250)));
            swipe.AddAction(finger.CreatePointerUp(MouseButton.Left));
            _s.Driver.PerformActions([swipe]);
        }

        _s.Require(UiSession.Id("MenuVersion"), "el menu lateral abierto", 5);
    }
}
