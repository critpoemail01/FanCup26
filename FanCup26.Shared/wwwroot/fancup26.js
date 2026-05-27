(function () {
    const timezoneCountries = new Map([
        ["Europe/Lisbon", "PT"],
        ["Atlantic/Azores", "PT"],
        ["America/Sao_Paulo", "BR"],
        ["America/Bahia", "BR"],
        ["America/Belem", "BR"],
        ["America/Fortaleza", "BR"],
        ["America/Recife", "BR"],
        ["America/Maceio", "BR"],
        ["America/Manaus", "BR"],
        ["America/Cuiaba", "BR"],
        ["America/Campo_Grande", "BR"],
        ["America/Rio_Branco", "BR"],
        ["America/Noronha", "BR"],
        ["America/Mexico_City", "MX"],
        ["America/Toronto", "CA"],
        ["America/Vancouver", "CA"],
        ["America/New_York", "US"],
        ["America/Chicago", "US"],
        ["America/Denver", "US"],
        ["America/Los_Angeles", "US"],
        ["America/Argentina/Buenos_Aires", "AR"],
        ["Europe/Paris", "FR"]
    ]);

    const supportedCountries = new Set(["PT", "BR", "MX", "US", "CA", "AR", "FR"]);

    function normalizeCountry(code) {
        const normalized = (code || "").toUpperCase();
        return supportedCountries.has(normalized) ? normalized : "";
    }

    function countryFromLocale(locale) {
        try {
            return normalizeCountry(new Intl.Locale(locale).region);
        } catch {
            const match = String(locale || "").match(/[-_]([A-Za-z]{2})\b/);
            return normalizeCountry(match && match[1]);
        }
    }

    window.fanCup26 = window.fanCup26 || {};
    window.fanCup26.getVisitorCountryCode = function () {
        const timezone = Intl.DateTimeFormat().resolvedOptions().timeZone;
        const timezoneCountry = timezoneCountries.get(timezone);
        if (timezoneCountry) {
            return timezoneCountry;
        }

        const languages = navigator.languages && navigator.languages.length
            ? navigator.languages
            : [navigator.language || ""];

        for (const language of languages) {
            const country = countryFromLocale(language);
            if (country) {
                return country;
            }
        }

        return "PT";
    };
})();
