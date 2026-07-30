window.dashboardTheme = {
    get: function () {
        try {
            return window.localStorage.getItem("home-dashboard-theme") || "system";
        } catch {
            return "system";
        }
    },
    set: function (theme) {
        const supportedTheme = ["system", "light", "dark"].includes(theme) ? theme : "system";
        try {
            window.localStorage.setItem("home-dashboard-theme", supportedTheme);
        } catch {
            // The MudThemeProvider still applies the selected theme for this circuit.
        }
    }
};
