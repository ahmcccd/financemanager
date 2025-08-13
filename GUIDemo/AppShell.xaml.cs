namespace GUIDemo;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

        Routing.RegisterRoute("Anzeigen", typeof(Anzeigen));
        Routing.RegisterRoute("WerteSetzen", typeof(WerteSetzen));
        Routing.RegisterRoute("TexteBearbeiten", typeof(TexteBearbeiten));

        Routing.RegisterRoute("GridDemo", typeof(GridDemo));

        Routing.RegisterRoute("ListViewDemo", typeof(ListViewDemo));

    }
}