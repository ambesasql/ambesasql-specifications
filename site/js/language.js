// Whoever comes from one of our sites has already chosen a language, so only a visit from outside is moved to Spanish.
{
    const spanishPage = document.currentScript.dataset.spanish;
    const origin = document.referrer === "" ? "" : new URL(document.referrer).hostname;
    const isFromOurSites = origin === location.hostname || origin === "ambesasql.com" || origin.endsWith(".ambesasql.com");

    if (/^es\b/i.test(navigator.language) && !isFromOurSites) {
        location.replace(spanishPage + location.search + location.hash);
    }
}
