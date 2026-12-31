# AmbesaSQL® specifications

What another program needs to work with AmbesaSQL® without reading its code, written for whoever implements it, and the site that publishes it, <https://specifications.ambesasql.com>. Each specification is in English and in Spanish; if they differ, the English one prevails.

| Specification | Version | English | Español |
|---|---|---|---|
| The AmbesaSQL® wire protocol: what a client and AmbesaSQL® Server say to each other over TLS | 1 | [page](https://specifications.ambesasql.com/protocol), [PDF](site/pdf/ambesasql-protocol-1-en.pdf) | [página](https://specifications.ambesasql.com/es/protocol), [PDF](site/pdf/ambesasql-protocol-1-es.pdf) |
| The `PASSWORD` type: how a password column stores and checks its values | 1 | [page](https://specifications.ambesasql.com/password), [PDF](site/pdf/ambesasql-password-1-en.pdf) | [página](https://specifications.ambesasql.com/es/password), [PDF](site/pdf/ambesasql-password-1-es.pdf) |

## The site

`site/` is published as it is: plain HTML, without JavaScript. This repository needs nothing from any other.

| What | Where |
|---|---|
| The pages, one per language | `site/*.html` and `site/es/*.html` |
| The addresses of the other sites, the headers and the 404 page | `site/staticwebapp.config.json`; the pages link to `/to/docs/...`, `/to/ambesasql/...`, `/to/converter` and `/to/legal`. Azure limits this file to 20 KB |
| The only script: an English page opens in Spanish when the browser is in Spanish, unless the visitor comes from one of our sites, where the language is already chosen. It stores nothing | `site/js/language.js`; each English page says its Spanish one in `data-spanish` |
| The help block at the end of every page, and the footer, the same in every AmbesaSQL® site | In the home page of each language; `dotnet run --project src/AmbesaSql.Specifications.LocalSite -- footer` copies both to the others. The groups and links of the footer are in `footer-en.txt` and `footer-es.txt`, next to the tests |
| Every page in Markdown, one file per language, at `/ai/pages-en.md` and `/ai/pages-es.md`. The search of ambesasql.com and the MCP server read them | Not in the repository: the publication writes them from the pages of `sitemap.xml`, with the argument `markdown <folder of the site>` of the program below |
| The program that shows the site on your machine and prints the PDFs | `src/AmbesaSql.Specifications.LocalSite` |
| The tests: links, pairs of languages, PDFs and headers | `tests/AmbesaSql.Specifications.Tests` |

It needs the .NET 11 SDK. To see the site at `https://localhost:7172`, with the same addresses, redirects and headers as when it is published:

```
dotnet run --project src/AmbesaSql.Specifications.LocalSite
```

The PDFs are printed from the pages, never written apart, so both say the same. Print them again after changing a specification (Windows, with Microsoft Edge); a test fails until you do:

```
dotnet run --project src/AmbesaSql.Specifications.LocalSite -- print
```

The tests. Those of the category `Browser` need Microsoft Edge:

```
dotnet test
```

## Publishing

Each push to the main branch runs the tests and publishes `site/` in Azure Static Web Apps (`.github/workflows/publish.yml`). The repository needs the secret `AZURE_STATIC_WEB_APPS_API_TOKEN_ICY_CLIFF_0A9371410`, the deployment token of the Static Web App.

## License and permission to implement

The text of each specification is licensed under [CC BY-ND 4.0](https://creativecommons.org/licenses/by-nd/4.0/): you may copy and share it, naming its author and without changing it. Independently of that license, everyone has a free, worldwide, non-exclusive and irrevocable permission to implement them, open source or commercial. The permission does not cover the AmbesaSQL® trademark. The whole text is in [LICENSE.md](LICENSE.md) and at the start of each specification.

© 2026 Sergi Ortiz Gómez. AmbesaSQL® is a registered trademark.
