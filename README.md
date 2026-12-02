# Kriseportal – IS-202 Gruppe 3

Kriseportal er en webapplikasjon utviklet i ASP.NET Core MVC som skal gjøre det enklere å registrere, administrere og få oversikt over tilgjengelige ressurser og behov i en krisesituasjon.

Løsningen skal bidra til å koble offentlige aktører som har behov for ressurser, med privatpersoner, frivillige organisasjoner og bedrifter som kan tilby hjelp.

Applikasjonen bruker MariaDB til lagring av informasjon og ASP.NET Core Identity til brukerregistrering, innlogging og tilgangsstyring. Både webapplikasjonen og databasen kan kjøres i Docker.

## Funksjonalitet

Applikasjonen inneholder følgende funksjonalitet:

- **Brukerregistrering og innlogging:** Brukere kan opprette konto og logge inn. Innlogging og tilgangsstyring håndteres gjennom ASP.NET Core Identity.
- **Registrering av behov:** Offentlige aktører kan registrere behov gjennom `/Need/Create`. Behovene lagres i MariaDB og knyttes til den innloggede brukeren.
- **Registrering av ressurser:** Ressursleverandører kan registrere tilgjengelige ressurser gjennom `/Resource/Create`. Informasjonen lagres i databasen.
- **Geografisk plassering:** Leaflet brukes til å velge geografisk plassering ved registrering av behov og ressurser. Koordinatene sendes sammen med skjemadataene.
- **Situasjonskart:** Registrerte behov og ressurser kan vises geografisk på kartet.
- **Oversikt over behov og ressurser:** Brukerne kan se registrert informasjon gjennom egne oversiktssider.
- **Brukerprofil:** Applikasjonen har egne sider for visning og redigering av brukerprofil.
- **Tilgangsstyring:** Brukerroller brukes til å begrense hvilke funksjoner ulike aktører har tilgang til.
- **Tofaktorautentisering** (2FA): Offentlige aktører må bruke tofaktorautentisering ved innlogging, mens ressursleverandører kan velge å aktivere det via brukerprofilen.

Løsningen er fortsatt under utvikling, og enkelte funksjoner og begrensninger kan endres frem mot ferdigstillelse.

## Brukerflyt

- **Offentlig aktør:** Logger inn med tofaktorautentisering, registrerer behov, finner tilgjengelige ressurser gjennom oversikter eller situasjonskartet og sender forespørsler til relevante ressursleverandører. Behovets status kan følges og oppdateres.

- **Ressursleverandør:** Logger inn, registrerer og administrerer egne ressurser, mottar forespørsler fra offentlige aktører og kan godkjenne eller avslå disse.

## Systemarkitektur

Kriseportalen er utviklet med ASP.NET Core MVC og følger Model-View-Controller-arkitekturen.

- **Models og ViewModels:** Representerer data og håndterer informasjon mellom brukergrensesnittet og applikasjonen.
- **Controllers:** Behandler forespørsler fra brukeren, validerer data og kommuniserer med databasen.
- **Views:** Razor-sider (`.cshtml`) som viser skjemaer, oversikter og detaljer.
- **Database:** MariaDB brukes til å lagre brukere, behov, ressurser og tilhørende informasjon.
- **Entity Framework Core:** Brukes til kommunikasjon mellom applikasjonen og databasen gjennom `ApplicationDbContext`.
- **ASP.NET Core Identity:** Håndterer brukerregistrering, innlogging og rollebasert tilgangsstyring.
- **Kart:** Leaflet brukes til geografisk plassering og visualisering av behov og ressurser.
- **Docker:** Docker Compose starter webapplikasjonen og MariaDB som separate containere.
- **.NET Aspire:** Brukes som alternativt utviklingsmiljø for å starte og administrere applikasjonen og databasen.


### Prosjektstruktur

- `Kriseportal.Web/Controllers/` – Controllers for applikasjonens funksjonalitet.
- `Kriseportal.Web/Models/` – Datamodeller og entiteter.
- `Kriseportal.Web/Viewmodels/` – ViewModels for skjemaer og visning.
- `Kriseportal.Web/Views/` – Razor Views for brukergrensesnittet.
- `Kriseportal.Web/DataAccess/` – Databasekontekst og datatilgang.
- `Kriseportal.Web/wwwroot/` – CSS, JavaScript, bilder og andre statiske filer.
- `Kriseportal.Web/Dockerfile` – Instruksjoner for bygging av webapplikasjonen i Docker.
- `docker-compose.yml` – Konfigurasjon for oppstart av webapplikasjon og database.
- `Kriseportal.AppHost/` – Oppstart og administrasjon av tjenester gjennom .NET Aspire.

## Drift og kjøreinstruksjoner

Kriseportalen kan kjøres på to måter:
1. Docker Compose – starter både webapplikasjonen og MariaDB.
2. .NET Aspire – brukes som alternativt utviklingsmiljø.

### Forutsetninger

Før oppstart må følgende være installert:

- Docker Desktop
- Git
- .NET SDK (ved utvikling med Aspire)
- JetBrains Rider, Visual Studio eller en annen egnet kodeeditor (ved utvikling)

**Viktig:** Docker Desktop må være startet før applikasjonen kjøres, også ved bruk av Aspire.

### 1. Kjør hele løsningen med Docker Compose

Dette er den anbefalte metoden for å starte hele løsningen.

**Steg 1: Klon prosjektet**

```bash
git clone https://github.com/JovnnaAlex/IS-202-1-26H-Gruppe-3.git
cd IS-202-1-26H-Gruppe-3
```
**Steg 2: Start Docker Desktop**

Åpne Docker Desktop og vent til Docker Engine kjører.

**Steg 3: Bygg og start applikasjonen**

Kjør følgende kommando fra prosjektets rotmappe:

```bash
docker compose up --build
```

Docker Compose vil:

- Starte MariaDB.
- Bygge og starte webapplikasjonen.
- Vente til databasen er klar før webapplikasjonen starter.
- Kjøre databasemigreringer og legge inn testdata ved oppstart.

**Steg 4: Åpne applikasjonen**

Åpne `http://localhost:8080` i nettleseren.

**Steg 5: Logg inn med en testbruker**

| Bruker | E-post | Passord |
|---|---|---|
| Offentlig aktør | kommune@kriseportal.test | Kriseportal1! |
| Ressursleverandør | ola@kriseportal.test | Kriseportal1! |

Innlogging ressursleverandør: `http://localhost:8080/Account/Login`

Innlogging offentlig aktør: `http://localhost:8080/Account/PublicLogin`

Registreringer for ressursleverandører: `http://localhost:8080/Account/Register`

Offentlige aktører må konfigurere tofaktorautentisering ved første innlogging og bruke en autentiseringsapp ved senere innlogginger.

**Steg 6: Stopp applikasjonen**

Trykk `Ctrl + C` i terminalen, og kjør:

```bash
docker compose down
```

For å slette databasen og alle lagrede data:

```bash
docker compose down -v
```

**Merk:** `-v` sletter også Docker-volumet som inneholder databasen.

### 2. Kjør løsningen med .NET Aspire

Aspire kan brukes under lokal utvikling.

1. Start Docker Desktop.
2. Åpne prosjektet i Rider eller Visual Studio.
3. Start `Kriseportal.AppHost`.
4. Åpne Aspire-dashboardet og finn adressen til webapplikasjonen.

Portnummeret til webapplikasjonen kan variere mellom utviklingsmiljøer.

### Database

Applikasjonen bruker MariaDB 11.4.

Ved kjøring med Docker Compose:

- Database: `kriseportal`
- Databaseport på vertsmaskinen: `3308`
- Intern databaseport: `3306`
- Databasen lagres i Docker-volumet `kriseportal-docker-data`.

Ved kjøring med Aspire brukes port `3307` for MariaDB i det nåværende oppsettet.

### Kjente begrensninger

- Docker-oppsettet er konfigurert for lokal utvikling og er ikke ment for produksjon.
- Databasepassordet ligger i `docker-compose.yml` og må håndteres sikrere ved eventuell produksjonssetting.
- Nøklene for innloggingscookies lagres inne i webcontaineren. Brukere kan derfor bli logget ut når containeren opprettes på nytt.
- Ressursleverandører kan slette egne ressurser, men ressurser med status «Reservert» kan ikke slettes.
- Innstillinger-siden har foreløpig begrenset funksjonalitet. Valgene lagres kun lokalt i nettleseren og er ikke koblet til databasen.

## Testing

Løsningen er testet lokalt på macOS og Windows med Docker Desktop. Testingen omfatter automatiserte tester og manuelle kontroller av sentrale funksjoner.

### 1. Automatiserte tester

Prosjektet inneholder automatiserte tester i `Kriseportal.Tests/`.

Testene kjøres fra prosjektets rotmappe med:

```bash
dotnet test
```

**Resultat fra siste testkjøring (macOS, 2. desember 2026):**

- Totalt: 63 tester
- Bestått: 63
- Feilet: 0
- Hoppet over: 0

Testprosjektet inneholder blant annet `AuthorizationTests.cs`, som kontrollerer tilgangsstyring.

De automatiserte testene er gjennomført etter at endringene fra `master` ble integrert.

### 2. Systemtesting

Systemtesting er gjennomført manuelt for å kontrollere at applikasjonens komponenter fungerer sammen.

| Testscenario | Forventet resultat | Resultat |
|---|---|---|
| Starte applikasjonen med `docker compose up --build` | Webapplikasjonen og MariaDB starter | Bestått |
| Kontrollere MariaDB | Databasen starter og blir markert som healthy | Bestått |
| Åpne applikasjonen | Forsiden vises på `localhost:8080` | Bestått |
| Logge inn som offentlig aktør | Brukeren får tilgang til offentlig dashboard | Bestått |
| Logge inn som ressursleverandør | Brukeren får tilgang til ressursleverandørens dashboard | Bestått |
| Registrere en ressurs | Registreringsskjemaet kan fylles ut og sendes inn | Bestått |
| Lagre ressurs i databasen | Ressursen lagres og kan hentes frem igjen | Bestått |
| Redigere en ressurs | Endringene lagres | Bestått |
| Deaktivere og reaktivere ressurs | Ressursens status kan endres | Bestått |
| Velge geografisk plassering | Brukeren kan plassere en markør på kartet | Bestått |
| Vise ressursdetaljer | Registrert informasjon og kartpunkt vises | Bestått |
| Slette en ressurs | Ressursen slettes, brukeren sendes til «Mine ressurser», og oversikten oppdateres | Bestått |
| Godkjenne ressursforespørsel | Behovet oppdateres til «Tildelt» når det er fullt dekket | Bestått |

### 3. Sikkerhetstesting

Sikkerhetstesting er gjennomført for å kontrollere at rollebasert tilgangsstyring fungerer.

| Testscenario | Forventet resultat | Resultat |
|---|---|---|
| Offentlig aktør logger inn | Brukeren sendes til riktig dashboard | Bestått |
| Ressursleverandør logger inn | Brukeren sendes til riktig dashboard | Bestått |
| Offentlig aktør forsøker å åpne ressursleverandørens dashboard | Tilgang nektes | Bestått |
| Ressursleverandør forsøker å åpne offentlig dashboard | Tilgang nektes | Bestått |

Applikasjonen benytter ASP.NET Core Identity for autentisering og rollebasert autorisering.

Sikkerhetstiltakene er testet gjennom automatiserte tester og manuelle kontroller. Dette er ikke en fullstendig sikkerhetsrevisjon.

### 4. Tofaktorautentiseringstesting (2FA)

Tofaktorautentisering er testet lokalt for både offentlige aktører og ressursleverandører.

| Testscenario | Forventet resultat | Resultat |
|---|---|---|
| Offentlig aktør logger inn | Innlogging krever kode fra autentiseringsapp | Bestått |
| Ressursleverandør hopper over 2FA | Valget huskes ved neste innlogging | Bestått |
| Ressursleverandør aktiverer 2FA | Neste innlogging krever passord og appkode | Bestått |
| Kontrollere 2FA-status | Brukerprofilen viser om 2FA er aktivert | Bestått |

### 5. Brukervennlighetstesting

Det er gjennomført manuelle kontroller av navigasjon og registreringsflyt.

| Testscenario | Forventet resultat | Resultat |
|---|---|---|
| Navigere fra ressursleverandørens sidemeny | Menyvalgene åpner riktige sider | Bestått |
| Åpne registreringsskjemaet | Riktig layout og sidemeny vises | Bestått |
| Gå fra registrering til forhåndsvisning | Informasjonen vises i riktig layout | Bestått |
| Åpne bekreftelsessiden | Bekreftelsen vises med riktig layout | Bestått |
| Trykke «Tilbake til dashboard» | Brukeren sendes til ressursleverandørens dashboard | Bestått |
| Teste applikasjonen i mobilvisning | Sider, navigasjon og skjemaer skal kunne brukes på mindre skjermer | Bestått med forbedringsbehov |
| Ekstern brukertest av 2FA | Testpersonen aktiverer 2FA og logger inn med appkode | Bestått |
| Godkjenning av forespørsel | Behovet endres til «Tildelt» på kartet når det er fullt dekket | Bestått |

Testene er gjennomført som manuelle funksjons- og brukervennlighetskontroller under utviklingen. Det er gjennomført en formell brukertest med eksterne testpersoner.

### 6. Videre testing og kjente mangler

Følgende funksjoner bør kontrolleres nærmere:

- Ressursoversikten på dashboardet bør kontrolleres mot dataene i databasen.
- Responsivt design bør testes systematisk på flere skjermstørrelser.
- Applikasjonen fungerer i mobilvisning, men det responsive designet er ikke optimalt. Videre forbedringer av mobiltilpasning og brukeropplevelse er planlagt frem mot Expo.

---

# KI-logg


## Edgar

**Verktøy:** ChatGPT

Jeg har brukt ChatGPT som støtte under utviklingen av Kriseportalen i IS-202. KI ble brukt til kodeforslag, stegvis veiledning, forklaring av programmeringsbegreper og feilsøking.

**Bruksområder:**

- **ViewModels:** Forklaringer og forslag til struktur for `NeedViewModel`, `ResourceViewModel`, `RegisterViewModel` og `LoginViewModel`. Dette inkluderte datatyper, properties, navngivning og valideringsregler.
- **Skjemaer og validering:** Hjelp med koblingen mellom registreringsskjemaer og ViewModels, kontroll av innsendte opplysninger med `ModelState.IsValid` og visning av feilmeldinger med `asp-validation-for`, blant annet i `Views/Need/Create.cshtml`.
- **Registrering, innlogging og utlogging:** Kodeforslag og veiledning under arbeidet med `AccountController`, `Views/Account/Register.cshtml` og `Views/Account/Login.cshtml`. Funksjonaliteten ble tilpasset prosjektets eksisterende `ApplicationUser` og ASP.NET Core Identity.
- **Matching:** Veiledning under utviklingen av matching mellom behov og ressurser, inkludert filtrering etter kategori og tilgjengelighet, MatchingController og ViewModels.
- **Kodegjennomgang og forbedringer:** Brukte ChatGPT som mentor for å gjennomgå eksisterende kode, identifisere forbedringsmuligheter og forstå hvorfor endringene var nødvendige.
- **Sikkerhet:** Veiledning ved begrensning av passordtilbakestilling og logging av passordlenker til utviklingsmiljøet, samt forklaring av CSRF-beskyttelse.
- **Database og feilhåndtering:** Hjelp med å implementere en tydelig feilmelding ved manglende tilkoblingsstreng.
- **Validering:** Forbedring av telefonnummer-validering slik at mellomrom ikke telles med i minimumskravet på åtte sifre.
- **Kodekvalitet:** Identifisering og fjerning av ubrukt Output Cache, midlertidig testkode og unødvendig sortering.
- **Programmeringsbegreper:** Forklaringer av Interface, Implementation, Dependency Injection, miljøer, caching og exceptions.
- **Kodeforståelse og feilsøking:** Forklaringer av GET og POST og hvordan Controllers, Views og ViewModels samarbeider. KI ble også brukt til hjelp med manglende `public`, feil property-navn og problemer med namespaces.
- **Testing og oppstart:** Veiledning ved testing av validering, brukerregistrering, innlogging, utlogging og feil innlogging, samt feilsøking ved oppstart med Visual Studio, Docker og Aspire.
- **Git og GitHub:** Hjelp med branches, commits, push, pull requests, oppdatering fra master, merging og håndtering av merge-konflikter.

Jeg har brukt konkrete kodeforslag fra KI og fått hjelp til å legge dem inn og tilpasse dem til prosjektets struktur. Registrering, innlogging, utlogging og feil innlogging ble testet lokalt. Jeg har også brukt KI til å forklare koden underveis, og har hatt behov for flere gjennomganger for å forstå logikken bak forslagene.

**Eksempler på spørsmål og temaer fra samtalene:**

- Hva er en ViewModel, og hva skal den gjøre?
- Hvordan kontrollerer vi skjemaopplysninger og viser feilmeldinger?
- Hvordan bygger vi registrering og innlogging på Identity-oppsettet som allerede finnes?
- Hvordan får jeg gruppens endringer inn i min branch?
- Hvordan håndterer jeg merge-konflikter og sender endringene mine til GitHub?
- Hva er Dependency Injection, og hvordan brukes det i prosjektet?
- Hvilke forbedringsmuligheter finnes i den eksisterende koden?
- Hvordan kan jeg begrense logging av passordlenker til utviklingsmiljøet?
- Hvordan håndterer jeg en manglende tilkoblingsstreng?
- Hvordan kan jeg validere antall sifre i et telefonnummer uten å telle mellomrom?
- Hva er CSRF, og hvordan beskytter applikasjonen seg mot dette?

Mot slutten av prosjektet brukte jeg ChatGPT som mentor for å forbedre kodeforståelsen min og gjennomgå eksisterende kode. Jeg forsøkte først å finne løsninger selv og fikk deretter tilbakemeldinger, hint, forklaringer og konkrete kodeforslag ved behov. Endringene ble implementert og testet lokalt av meg. Passordtilbakestillingen ble testet i utviklingsmiljøet, men ikke i produksjonsmiljøet.
---

## Jovnna Alex Guttorm (Github: JovnnaAlex, AlexErHer) 

**Verktøy:** ChatGPT
Jeg har brukt ChatGPT som støtte gjennom utviklingen av Kriseportalen i IS-202. KI har hovedsakelig blitt brukt til å forstå programmeringskonsepter, få veiledning under implementering, feilsøking og bruk av Git og GitHub.

**Bruksområder:**
- **ASP.NET Core MVC:** Veiledning i utviklingen av Views/Need/Create.cshtml, inkludert Razor Views, asp-for, ViewModels, validering og skjemafunksjonalitet.
- **Leaflet og kart:** Hjelp til å forstå hvordan kartet kobles til registreringsskjemaet, og hvordan breddegrad og lengdegrad håndteres.
- **Git og GitHub:** Veiledning om opprettelse av branches, merging, oppdatering fra master, håndtering av merge konflikter og feilmeldinger. 
- **Frontend og design:** Diskusjoner om hvordan felles layout og navigasjon kunne utvikles i samarbeid med Figma-designet.
-**Prosjektplanlegging:** Veiledning rundt GitHub Projects, backlog, sprintplanlegging, arbeidsfordeling og avhengigheter mellom oppgaver. 
-**Testing og dokumentasjon:** Hjelp til å forstå hvilke tester som bør gjennomføres for å kontrollere at funksjonaliteten oppfyller prosjektkravene.
  
**Eksempler på prompter:**
- «Hvordan bruker jeg asp-for for å koble inputfeltene i skjemaet til properties i NeedViewModel?»
- «Hvorfor er det viktig å holde Controller, View og ViewModel adskilt i MVC-arkitekturen?»
- «Hvordan kobler jeg Leaflet og map.js til id="map" i `Create.cshtml`?»
- «Hvorfor er det viktig å validere data både i Razor Views og på serversiden?»
- «Hva forteller resultatene fra automatiserte tester om applikasjonens funksjonalitet?»

---

## Sara

**Verktøy:** ChatGPT

Jeg har brukt ChatGPT som støtte under utviklingen av Kriseportalen i IS-202. KI har hovedsakelig blitt brukt til veiledning innen ASP.NET Core MVC, frontendutvikling, design, feilsøking og Git/GitHub.

**Bruksområder:**

- **ASP.NET Core MVC:** Veiledning i utviklingen av Controllers, bruk av GET og POST, ViewModels og hvordan ulike deler av systemet kommuniserer.
- **Innlogging og brukerroller:** Støtte til implementering av registrering og innlogging med ASP.NET Core Identity, samt rollebasert tilgang for ressursleverandører.
- **Frontend og design:** Brukt som støtte til utviklingen av ressursleverandørportalen, inkludert dashboard, navigasjon, layout, fargevalg og ikoner.
- **Logo og visualisering:** Brukt KI til å visualisere egne designideer og skisser basert på krav og ønsker jeg har definert, samt videreutvikle logo og visuelle elementer.
- **Testing og feilsøking:** Veiledning ved integrering av Controllers, Views og ViewModels, samt feilsøking knyttet til Docker, Aspire og databasen.
- **Git og GitHub:** Støtte til branching, merging, håndtering av konflikter og oppdatering av kode i gruppens repository.

KI-forslagene ble vurdert og tilpasset prosjektets eksisterende struktur, funksjonelle krav og design. Jeg har selv tatt valg knyttet til utforming, funksjonalitet og videre utvikling av løsningen.

**Eksempler på prompter:**
- «Hvordan kan jeg strukturere Controllers og Views for å sikre god sammenheng mellom frontend og backend?»
- «Hvordan kan jeg implementere rollebasert innlogging med ASP.NET Core Identity?»
- «Hvordan kan jeg utvikle et oversiktlig dashboard med god navigasjon og tydelig visuell struktur?»
- «Hvordan kan jeg visualisere og videreutvikle et design basert på egne skisser og krav?»
- «Hvordan kan jeg koble eksisterende funksjonalitet til nye sider uten å påvirke andre deler av systemet?»
- «Hvordan kan jeg feilsøke problemer med Docker og Aspire under lokal utvikling?»
- «Hvordan kan jeg håndtere merge-konflikter og holde min branch oppdatert?»
- «Hvordan kan jeg endre prioritets- og tilgjengelighetsverdier til norske visningsnavn, gjøre telefonnummeret klikkbart og sikre at kun Akutt og Høy merkes som Haster?»

---

## Ada Ripegutu Valle (GitHub: adarv22)

**Verktøy:** ChatGPT

Jeg har brukt ChatGPT som samtalepartner og veileder gjennom utviklingen av Kriseportalen. Jeg forklarer hva jeg jobber med, stiller spørsmål og diskuterer forslag. Når jeg står fast eller får en feilmelding, ber jeg om en forklaring og går gjennom løsningen steg for steg.

### Bruksområder

- **Kartfunksjonalitet:** Utvikling og feilsøking med Leaflet og JavaScript, blant annet plassering av markører og overføring av koordinater til registreringsskjemaet.
- **Programmering:** Forståelse av hvordan kontrollere, Razor-visninger og felles layout henger sammen i ASP.NET Core MVC, og hjelp til å tolke feilmeldinger.
- **Innlogging og tofaktorautentisering:** Veiledning i arbeidet med egen innlogging for offentlige aktører, verifisering med kode i ASP.NET Core Identity og flyten for glemt passord.
- **Git og GitHub:** Hjelp med branches, commits, merging og pull requests, og med å håndtere lokale endringer før jeg bytter branch.
- **Docker, MariaDB og testing:** Oppstart av applikasjonen og databasen, tolking av terminalmeldinger og kontroll av testdata før opprydding i den lokale databasen.
- **Dokumentasjon:** Strukturering og oppdatering av README med systemarkitektur, kjøreinstruksjoner og testresultater.

### Eksempler på spørsmål jeg har stilt

- «Hvordan lager jeg et Leaflet-kart hvor brukeren kan klikke og plassere en markør?»
- «Hvordan kobler jeg `map.js` til registreringsskjemaet?»
- «Hva betyr feilen om `Scripts`-seksjonen i `_Layout.cshtml`?»
- «Hvordan håndterer jeg steget der en offentlig aktør skal skrive inn tofaktorkoden etter å ha logget inn med passord?»
- «Hvordan sjekker jeg hvilke endringer som ikke er committet eller pushet i Git i Rider?»
- «Hvordan tester jeg at Docker Compose starter både appen og databasen?»
- «Hvordan dokumenterer jeg prosjektets funksjonalitet og testing i README?»

Jeg har brukt forslagene fra ChatGPT som støtte til å forstå og løse problemer. Jeg har selv vurdert hvilke forslag som passer i prosjektet, gjort endringene og testet løsningene.

---
## Emma Sofie

**Verktøy:** Claude

Jeg har brukt Claude som veileder gjennom arbeidet med ressursskjema, database, testdata og kart i Kriseportalen. Jeg forklarer hva jeg skal gjøre, ber om en plan i små steg og skriver koden selv, slik at jeg kan forklare den med egne ord. I felles filer gjør jeg bare små, målrettede endringer, og jeg sjekker `git diff --stat` før hver commit.

**Bruksområder:**
- **Hjelp til planlegging:** Dele større oppgaver opp i steg med egen commit, for eksempel situasjonskartet med Leaflet (B14), kartfilteret og «Akutt nå»-lista (B29) og beredskap per kommune vektet mot innbyggertall (B31).
- **Støtte i koden:** Forståelse av Razor og MVC i `Views/Resource/Create.cshtml`, blant annet hvordan `asp-for` kobler skjemafeltene til `ResourceViewModel` og hvorfor koordinatene sendes gjennom skjulte felt. Senere forklaring av EF Core og migrasjoner, struktur for testdataene i `DataSeeder`, faredata fra NVE som kartlag (B30), avstandsvelger for ressurser nær et behov (B20) og `RequestService` med enhetstester.
- **Match og Request (B15):** Forklaring av entitetene etter modell 1.2, med UNIQUE(NeedId, ResourceId), cascade-sletting og CHECK på antall. Jeg kjørte migrasjonen og testet i MariaDB at dobbel kobling og antall 0 blir avvist, og at forespørsler slettes sammen med koblingen.
- **Feilsøking:** Koordinater som ble vist som `0,0` på resultatsiden, webappen som ikke fant databasen i Docker Compose, en sårbarhet i MySqlConnector og at bygget feilet etter merge.
- **Alternative forklaringer:** Når jeg ikke forsto et svar, ba jeg om en enklere forklaring eller et eksempel fra vårt eget prosjekt, for eksempel forskjellen på `.html` og `.cshtml`, hvordan data går fra databasen gjennom `MapController` til kartet som JSON, og forskjellen på autentisering og autorisering.

**Hva jeg har lært:**
KI har gjort at jeg kommer raskere i gang, men læringen kom når jeg testet og feilsøkte selv. Ikke alle forslag passet prosjektet. Vi måtte for eksempel holde oss på EF Core 9 fordi Pomelo ikke støtter EF Core 10. Jeg har lært å stille mer presise spørsmål, kontrollere svarene mot dokumentasjonen og teste i MariaDB og på mobilbredde før jeg lager en pull request.

**Eksempler på prompter:**
- «Filen min skal være en html, men det finnes også cshtml. Hva er forskjellen?»
- «Markøren på resultatsiden havner midt i havet. Vi tror det har med koordinatene å gjøre. Hva kan være feilen?»
- «Hvordan kobler jeg ASP.NET Core til MariaDB med EF Core og Pomelo?»
- «Jeg vil lage et situasjonskart med Leaflet der behovene vises etter prioritet. Kan du dele det opp i steg jeg kan gjøre selv?»
- «Webappen finner ikke databasen når jeg kjører Docker Compose. Hva kan være feilen?»
- «Hvordan sørger jeg for at samme ressurs ikke kan kobles to ganger til samme behov?»
- «Kan du forklare dette på en enklere måte, med et eksempel fra vårt prosjekt?»

Forslag fra KI ble vurdert, tilpasset prosjektets struktur og testet lokalt før koden ble lagt inn i GitHub.

---

## Almir Sopa (GitHub: 8m1lee)

**Verktøy:** Claude

Jeg brukte Claude som støtte under arbeidet med `Views/Need/Details.cshtml`, `Views/Resource/Details.cshtml` og `wwwroot/css/details.css`. Dette er sidene som viser informasjonen som brukeren har sendt inn, kartpunktet for valgt lokasjon og det responsive designet på resultatsidene.

KI ble brukt som støtte under utviklingen og til å forstå hvordan Details-sidene kunne kobles til dataene som ble sendt inn gjennom ViewModels. Jeg skrev selv koden inn i VS Code, satte sammen filene i prosjektet, rettet feil og fulgte opp arbeidet gjennom Git og GitHub.

Forslag fra KI ble vurdert og tilpasset prosjektet før koden ble lagt inn i GitHub.

**Backend:**

I oppgaven hadde jeg ansvar for B06 (ApplicationUser og roller), B08 (fjerne rester fra Aspire-malen), B12 (tilgangsstyring), B13 (statusflyt for behov), glemt passord og B38 (rydding i testprosjektet). Jeg kartla hva som manglet ut fra casen og koden i master, planla arbeidet, testet med `dotnet build` og `dotnet test`, og håndterte grener, merge og pull requests. Claude ble brukt som støtte til kodeutkast, forklaringer og feilsøking. Jeg gikk gjennom og godkjente alle endringer før de ble pushet.
