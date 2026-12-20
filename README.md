# DeployTrack

Diegimų sekimo sistema. Galutinė projekto ataskaita.

| | |
|---|---|
| Modulis | T120B165 Saityno taikomųjų programų projektavimas |
| Studentas | Viktoras Timofejevas, IFF-3/9 |
| Dėstytojai | Patrikas Armalis, Rasa Mažutienė |
| Institucija | Kauno technologijos universitetas, Informatikos fakultetas |
| Data | 2026 m. gruodis |

## Turinys

1. [Sprendžiamo uždavinio aprašymas](#1-sprendžiamo-uždavinio-aprašymas)
2. [Pasirinktos technologijos](#2-pasirinktos-technologijos)
3. [Sistemos architektūra](#3-sistemos-architektūra)
4. [Naudotojo sąsajos projektas](#4-naudotojo-sąsajos-projektas)
5. [API specifikacija](#5-api-specifikacija)
6. [Paleidimas](#6-paleidimas)
7. [Išvados](#7-išvados)

## 1. Sprendžiamo uždavinio aprašymas

Kai komanda prižiūri kelis projektus ir kiekvieną jų diegia į kelias aplinkas (kūrimo,
testavimo, parengiamąją, produkcinę), sunku atsakyti į paprastus klausimus. Kuri versija
dabar veikia produkcinėje aplinkoje? Kas ją ten įdiegė ir kada? Ar kas nors tą diegimą
patvirtino?

Atsakymai paprastai išsibarstę po CI sistemos žurnalus, pokalbių kanalus ir skaičiuokles,
todėl prieš išleidimą tenka klausinėti kolegų. Be to, niekas netrukdo kūrėjui įdiegti
versiją į produkcinę aplinką be jokio patvirtinimo.

### 1.1. Sistemos paskirtis

DeployTrack registruoja diegimus vienoje vietoje ir riboja, kas gali diegti į apsaugotas
aplinkas. Sistemą sudaro dvi dalys: saityno paslauga (API), kuri saugo duomenis, ir
internetinė aplikacija, per kurią naudotojai su tais duomenimis dirba.

Įprasta eiga atrodo taip:

1. Administratorius sukuria projektą ir jo aplinkas. Kiekvienai aplinkai jis nurodo, ar
   diegimą į ją turi patvirtinti išleidimų vadovas.
2. Kūrėjas užregistruoja diegimą į pasirinktą aplinką.
3. Jei aplinkai patvirtinimo nereikia, diegimas iš karto gauna būseną „patvirtintas“.
   Kitu atveju jis laukia.
4. Išleidimų vadovas laukiantį diegimą patvirtina arba atmeta.
5. Kai diegimas baigiasi, kūrėjas pažymi rezultatą. Projekto apžvalgoje matyti, kuri
   versija veikia kiekvienoje aplinkoje.

### 1.2. Taikomosios srities objektai

Sistemoje yra trys taikomosios srities objektai. Juos sieja grandinė su ryšiais vienas su
daug: projektas turi daug aplinkų, aplinka turi daug diegimų.

| Objektas | Ką reiškia | Laukai |
|----------|------------|--------|
| Projektas | Programinės įrangos projektas, kurio diegimai sekami | pavadinimas, aprašymas, repozitorijos adresas, logotipas, sukūrimo data |
| Aplinka | Projekto aplinka, į kurią diegiama | pavadinimas, tipas, adresas, regionas, spalva, ar reikia patvirtinimo |
| Diegimas | Vienas kartas, kai versija įdiegiama į aplinką | versija, commit SHA, būsena, išleidimo aprašas, diegimo laikas, autorius |

Aplinkos tipai: kūrimo, testavimo, parengiamoji, produkcinė. Diegimo būsenos: laukia
patvirtinimo, patvirtintas, atmestas, vykdomas, sėkmingas, nepavykęs, atšauktas.

Naudotojas į šią grandinę neįeina. Diegimas saugo tik jį užregistravusio naudotojo
identifikatorių. Hierarchija matyti ir API keliuose:

```
GET /api/projects/1/environments/4/deployments
GET /api/projects/1/environments/4/deployments/20
```

Projekto apžvalgos atsakymą API sudaro iš visų trijų objektų: ji grąžina projekto aplinkas
kartu su kiekvienoje jų dabar veikiančia versija.

```
GET /api/projects/1/overview
```

### 1.3. Funkciniai reikalavimai

Sistemoje yra trys rolės: kūrėjas, išleidimų vadovas ir administratorius. Užsiregistravęs
naudotojas gauna kūrėjo rolę, kitas roles priskiria administratorius.

Neprisijungęs naudotojas gali:

1. Peržiūrėti sistemos pristatymo puslapį.
2. Užsiregistruoti.
3. Prisijungti.

Kūrėjas gali:

1. Atsijungti.
2. Peržiūrėti projektų sąrašą, jame ieškoti ir jį puslapiuoti.
3. Peržiūrėti projekto aplinkas ir kiekvienos aplinkos diegimų istoriją.
4. Užregistruoti diegimą į aplinką, kuriai patvirtinimo nereikia.
5. Pateikti diegimą patvirtinti, kai aplinkai patvirtinimo reikia.
6. Redaguoti ir šalinti tik savo diegimus, kol jie neįvykdyti.
7. Pažymėti savo patvirtinto diegimo rezultatą: sėkmingas arba nepavykęs.
8. Peržiūrėti projekto apžvalgą su kiekvienoje aplinkoje veikiančia versija.

Išleidimų vadovas gali tą patį, ką kūrėjas, ir dar:

1. Patvirtinti arba atmesti diegimus į apsaugotas aplinkas.
2. Atšaukti dar neprasidėjusį diegimą.

Administratorius gali:

1. Kurti, redaguoti ir šalinti projektus.
2. Kurti, redaguoti ir šalinti projekto aplinkas.
3. Nurodyti, kurioms aplinkoms diegimą reikia patvirtinti.
4. Keisti naudotojų roles.
5. Redaguoti ir šalinti bet kurį diegimą.

## 2. Pasirinktos technologijos

| Sritis | Technologija | Kodėl pasirinkta |
|--------|--------------|------------------|
| Serverio pusė | ASP.NET Core (.NET 10) Web API | OpenAPI ir JWT palaikymas yra karkase, modulio užsiėmimai vedami su .NET |
| Duomenų prieiga | Entity Framework Core 10, Npgsql | Migracijos ir LINQ užklausos filtravimui bei puslapiavimui |
| Duomenų bazė | PostgreSQL 17 | Atviro kodo, debesų paslaugos ją siūlo kaip valdomą paslaugą |
| Kliento pusė | React 19, TypeScript, Vite | Komponentai kartojasi daugelyje langų, tipai sutampa su API DTO |
| Autentifikacija | JWT (HS256) su refresh žetonais | Serveris nesaugo sesijos tarp užklausų |
| API dokumentacija | OpenAPI 3.1, Scalar | Specifikaciją karkasas generuoja iš kodo |
| API testavimas | Postman | Vienas rinkinys apima visus metodus ir klaidų atvejus |
| Talpinimas | Azure App Service, Azure Database for PostgreSQL | Serverio priežiūra lieka Azure pusėje. Lokaliai duomenų bazė veikia Docker konteineryje |

## 3. Sistemos architektūra

![Sistemos DeployTrack diegimo diagrama](docs/diegimo-diagrama.png)

*1 pav. Sistemos DeployTrack diegimo diagrama*

Sistemą sudaro trys mazgai. Naudotojo naršyklė per HTTPS gauna aplikacijos failus (HTML,
JavaScript, CSS) iš Azure App Service svetainės `deploytrack-web`. Ten juos pateikia Node.js
procesų valdyklė pm2. Aplikacija naršyklėje kreipiasi į API svetainę `deploytrack-api`
(.NET 10) per HTTPS ir gauna JSON atsakymus. Abi svetainės veikė tame pačiame App Service
plane B1 Italy North regione. API jungiasi prie Azure Database for PostgreSQL Flexible
Server (PostgreSQL 17, B1ms, Poland Central regionas) per TCP 5432 prievadą, ryšys
šifruojamas SSL.

Aplikacija ir API yra skirtinguose domenuose, todėl API priima naršyklės užklausas tik iš
aplikacijos adreso (CORS). Slaptos reikšmės (JWT raktas, duomenų bazės prisijungimas,
demonstracinių naudotojų slaptažodis) buvo nustatytos API svetainės aplinkos kintamuosiuose
ir repozitorijoje nelaikomos. Debesyje demonstracinių naudotojų slaptažodis skyrėsi nuo
nurodyto `appsettings.json`.

Azure statinių svetainių paslauga (Static Web Apps) aplikacijai būtų tikusi labiau, tačiau
studentų prenumeratos regionų politika jos neleido. Todėl aplikacijai panaudota antra App
Service svetainė tame pačiame plane.

Sistema veikė debesyje gynimo metu (2026-12-11). Po gynimo debesies resursai ištrinti, kad
nebūtų naudojami prenumeratos kreditai, todėl ankstesni `azurewebsites.net` adresai
nebeveikia. Sistemą galima paleisti lokaliai, kaip aprašyta [6 skyriuje](#6-paleidimas).

## 4. Naudotojo sąsajos projektas

Prieš kuriant aplikaciją buvo nubraižyti šeši langų eskizai (wireframes). Jie saugomi
`docs/wireframes` aplanke SVG formatu. Toliau prie kiekvieno eskizo pateikta realizuoto lango
iškarpa. Iškarpos padarytos lokaliai paleistoje aplikacijoje su demonstraciniais duomenimis:
kompiuterio lango plotis 1280 px, telefono 390 px.

Visuose languose yra ta pati antraštė ir poraštė. Klaidos ir patvirtinimai rodomi pačiame
puslapyje arba modaliniame lange, naršyklės `alert()` nenaudojamas.

### 4.1. Pristatymo puslapis

Neprisijungusiam naudotojui rodomas sistemos aprašymas, nuorodos į registraciją ir
prisijungimą bei trys funkcijų kortelės. Siauresniame nei 768 px ekrane kortelės išsidėsto
vienu stulpeliu.

<table>
<tr><th>Eskizas</th><th>Realizacija</th></tr>
<tr>
<td width="50%"><img src="docs/wireframes/01-landing.svg" alt="Pristatymo puslapio eskizas"></td>
<td width="50%"><img src="docs/screenshots/01-landing.png" alt="Pristatymo puslapis"></td>
</tr>
</table>

*2 pav. Pristatymo puslapis*

### 4.2. Prisijungimas

Neteisingai įvedus duomenis, klaida rodoma virš mygtuko. Iškarpoje matyti atsakymas į
neteisingą slaptažodį.

<table>
<tr><th>Eskizas</th><th>Realizacija</th></tr>
<tr>
<td width="50%"><img src="docs/wireframes/02-login.svg" alt="Prisijungimo eskizas"></td>
<td width="50%"><img src="docs/screenshots/02-login.png" alt="Prisijungimo langas"></td>
</tr>
</table>

*3 pav. Prisijungimo langas*

### 4.3. Projektų sąrašas

Projektai rodomi kortelėmis, virš jų yra paieškos laukas. Administratorius dar mato mygtuką
naujam projektui ir kiekvienos kortelės redagavimo bei šalinimo piktogramas. Kitos rolės šių
valdiklių nemato.

<table>
<tr><th>Eskizas</th><th>Realizacija</th></tr>
<tr>
<td width="50%"><img src="docs/wireframes/03-projects.svg" alt="Projektų sąrašo eskizas"></td>
<td width="50%"><img src="docs/screenshots/03-projects.png" alt="Projektų sąrašas, prisijungus administratoriumi"></td>
</tr>
</table>

*4 pav. Projektų sąrašas (administratorius)*

### 4.4. Projekto apžvalga

Kiekviena aplinka rodoma atskira kortele su joje veikiančia versija, commit SHA ir diegimo
data. Spalvota juosta kairėje atitinka aplinkos spalvą. Apsaugota aplinka pažymėta užrašu
„Requires approval“. Iškarpa padaryta prisijungus kūrėju, todėl mygtuko naujai aplinkai
nėra.

<table>
<tr><th>Eskizas</th><th>Realizacija</th></tr>
<tr>
<td width="50%"><img src="docs/wireframes/04-project-overview.svg" alt="Projekto apžvalgos eskizas"></td>
<td width="50%"><img src="docs/screenshots/04-project-overview.png" alt="Projekto apžvalga, prisijungus kūrėju"></td>
</tr>
</table>

*5 pav. Projekto apžvalga (kūrėjas)*

### 4.5. Aplinkos diegimai ir diegimo registravimas

Lentelėje rodoma aplinkos diegimų istorija, ją galima filtruoti pagal būseną ir datas.
Veiksmų mygtukai kiekvienoje eilutėje sudaromi iš to diegimo `_links` sąrašo, kurį grąžina
API. Todėl išleidimų vadovas prie laukiančio diegimo mato „Approve“, „Reject“ ir „Cancel“, o
kūrėjas jų nemato. Diegimas registruojamas modaliniame lange.

<table>
<tr><th>Eskizas</th><th>Realizacija</th></tr>
<tr>
<td width="50%" rowspan="2"><img src="docs/wireframes/05-deployments-modal.svg" alt="Diegimų lentelės ir registravimo lango eskizas"></td>
<td width="50%"><img src="docs/screenshots/05-deployments.png" alt="Produkcinės aplinkos diegimai, prisijungus išleidimų vadovu"></td>
</tr>
<tr>
<td><img src="docs/screenshots/05-deployments-modal.png" alt="Diegimo registravimo langas"></td>
</tr>
</table>

*6 pav. Produkcinės aplinkos diegimai ir registravimo langas (išleidimų vadovas)*

### 4.6. Telefono vaizdas ir meniu

Siauresniame nei 768 px ekrane navigacija paslepiama po meniu mygtuku. Paspaudus jį, meniu
išsiskleidžia virš turinio.

<table>
<tr><th>Eskizas</th><th>Realizacija, meniu uždarytas</th><th>Realizacija, meniu atidarytas</th></tr>
<tr>
<td width="50%"><img src="docs/wireframes/06-mobile-menu.svg" alt="Telefono vaizdo eskizas"></td>
<td width="25%"><img src="docs/screenshots/06-mobile.png" alt="Projektų sąrašas telefone"></td>
<td width="25%"><img src="docs/screenshots/06-mobile-menu.png" alt="Atidarytas meniu telefone"></td>
</tr>
</table>

*7 pav. Projektų sąrašas telefone (kūrėjas)*

## 5. API specifikacija

### 5.1. Specifikacijos failas

Visa API aprašyta OpenAPI 3.1 formatu faile [`api-spec.yaml`](api-spec.yaml). Pagrindą
sugeneravo ASP.NET Core (`Microsoft.AspNetCore.OpenApi`) iš valdiklių atributų. Prie jo
pridėti lietuviški metodų ir atsakymo kodų aprašai bei pavyzdžiai iš realių užklausų. Tą
patį dokumentą paleista API pateikia adresu `/openapi/v1.json`, o naršyklėje jį galima
peržiūrėti ir bandyti per Scalar (`/scalar`).

API turi 27 metodus:

| Grupė | Metodų | Kas tai |
|-------|--------|---------|
| Autentifikacija | 5 | registracija, prisijungimas, žetono atnaujinimas, atsijungimas, prisijungęs naudotojas |
| Projektai | 6 | CRUD ir projekto apžvalga |
| Aplinkos | 5 | CRUD |
| Diegimai | 9 | CRUD ir keturi būsenos keitimo veiksmai |
| Naudotojai | 2 | sąrašas ir rolės keitimas |

### 5.2. Bendros taisyklės

Visiems metodams, išskyrus registraciją, prisijungimą ir žetono atnaujinimą, reikia
antraštės `Authorization: Bearer <accessToken>`. Prieigos žetonas yra JWT, pasirašytas
HS256. Jame yra naudotojo identifikatorius (`sub`), el. paštas, rolė ir unikalus žetono
numeris (`jti`). Žetonas galioja 15 min., o refresh žetonas 7 d. Refresh žetonas tinka
vieną kartą: kiekvienas atnaujinimas jį pakeičia nauju.

Diegimo būseną nustato serveris. Užklausos turinyje būsenos lauko nėra, todėl būsena
keičiasi tik šiais veiksmais:

| Veiksmas | Iš būsenos | Į būseną | Kas gali |
|----------|------------|----------|----------|
| registracija | | PendingApproval arba Approved, pagal aplinką | prisijungęs naudotojas |
| approve | PendingApproval | Approved | išleidimų vadovas, administratorius |
| reject | PendingApproval | Rejected | išleidimų vadovas, administratorius |
| cancel | PendingApproval, Approved | Cancelled | išleidimų vadovas, administratorius |
| complete | Approved, InProgress | Succeeded arba Failed | autorius, administratorius |

Kiekvienas projektas, aplinka ir diegimas atsakyme turi `_links` sąrašą. Jame yra tik tie
veiksmai, kuriuos prisijungęs naudotojas gali atlikti tuo metu. Sąrašai grąžinami puslapiais
(`page`, `pageSize`, ne daugiau nei 50 įrašų) su nuorodomis `first`, `prev`, `next`, `last`.

Klaidos grąžinamos `application/problem+json` formatu (RFC 9457). Kodų reikšmės visai API:

| Kodas | Kada grąžinamas |
|-------|-----------------|
| 200 | Užklausa įvykdyta, atsakyme yra resursas |
| 201 | Resursas sukurtas, `Location` antraštėje yra jo adresas |
| 204 | Užklausa įvykdyta, atsakymas be turinio |
| 400 | Užklausos nepavyko perskaityti: sugadintas JSON, netinkamas reikšmės tipas, neteisingi užklausos parametrai |
| 401 | Nėra prieigos žetono, jis netinkamas, pasibaigęs arba atšauktas; neteisingas el. paštas ar slaptažodis |
| 403 | Rolė neleidžia atlikti veiksmo arba diegimas priklauso kitam naudotojui |
| 404 | Resursas nerastas arba nepriklauso nurodytam tėviniam resursui |
| 409 | Pavadinimas užimtas, trinamas resursas dar turi vaikinių įrašų arba būsena neleidžia veiksmo |
| 422 | JSON perskaitytas, bet reikšmės pažeidžia validacijos taisykles |

Toliau aprašytas kiekvienas metodas: ką jis daro, kas gali jį kviesti, kokius kodus jis
grąžina ir kaip atrodo užklausa bei atsakymas. Pavyzdžiai gauti iš lokaliai paleistos API su
pradiniais duomenimis. Žetonai juose sutrumpinti.

### 5.3. Autentifikacija

#### `POST /api/auth/register`

Užregistruoja naują naudotoją. Naujam naudotojui visada suteikiama kūrėjo (Developer) rolė, o lauką role, jei jis atsiųstas, serveris ignoruoja. Kviesti gali: neprisijungęs naudotojas.

| Kodas | Reikšmė |
|-------|---------|
| 201 | Naudotojas sukurtas. Atsakyme grąžinamas naudotojas be slaptažodžio. |
| 400 | Užklausos nepavyko perskaityti: sugadintas JSON arba netinkamas reikšmės tipas. |
| 409 | Naudotojas su tokiu el. paštu jau yra. |
| 422 | Neteisingas el. pašto formatas arba slaptažodis trumpesnis nei 8 simboliai. |

<details>
<summary>Pavyzdys, 201 Created</summary>

```http
POST /api/auth/register
Content-Type: application/json

{
  "email": "ona@deploytrack.test",
  "password": "Saugus-slaptazodis-1"
}
```

```http
HTTP/1.1 201 Created
Location: http://localhost:5233/api/auth/me
Content-Type: application/json

{
  "id": 5,
  "email": "ona@deploytrack.test",
  "role": "Developer",
  "createdAt": "2026-12-20T08:54:24.6303275Z"
}
```

</details>

<details>
<summary>Pavyzdys, 409 Conflict</summary>

```http
POST /api/auth/register
Content-Type: application/json

{
  "email": "ona@deploytrack.test",
  "password": "Saugus-slaptazodis-1"
}
```

```http
HTTP/1.1 409 Conflict
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "Conflict",
  "status": 409,
  "detail": "A user with email 'ona@deploytrack.test' already exists.",
  "traceId": "00-b29968aaa046ced8af7e47aa63c5f0be-02ffa1dc6e5c08d9-00"
}
```

</details>

<details>
<summary>Pavyzdys, 422 Unprocessable Entity</summary>

```http
POST /api/auth/register
Content-Type: application/json

{
  "email": "ne-el-pastas",
  "password": "123"
}
```

```http
HTTP/1.1 422 Unprocessable Entity
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc4918#section-11.2",
  "title": "Validation failed",
  "status": 422,
  "errors": {
    "email": [
      "The Email field is not a valid e-mail address."
    ],
    "password": [
      "The field Password must be a string with a minimum length of 8 and a maximum length of 100."
    ]
  },
  "traceId": "00-4889ec4e63c8158792d13e5a3c011501-32f912c757a45841-00"
}
```

</details>

#### `POST /api/auth/login`

Patikrina el. paštą ir slaptažodį ir grąžina prieigos (access) bei atnaujinimo (refresh) žetonus. Kviesti gali: neprisijungęs naudotojas.

| Kodas | Reikšmė |
|-------|---------|
| 200 | Prisijungta. Prieigos žetonas galioja 15 min., refresh žetonas 7 d. |
| 400 | Užklausos nepavyko perskaityti: sugadintas JSON arba netinkamas reikšmės tipas. |
| 401 | Neteisingas el. paštas arba slaptažodis. Abiem atvejais pranešimas tas pats. |
| 422 | Nenurodytas el. paštas arba slaptažodis. |

<details>
<summary>Pavyzdys, 200 OK</summary>

```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "ona@deploytrack.test",
  "password": "Saugus-slaptazodis-1"
}
```

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ...",
  "accessTokenExpiresAt": "2026-12-20T09:09:24.7227008Z",
  "refreshToken": "AZiOuf8Y/dMLB9vISlngUUhXr4rpzbIkWwBxRSvy...",
  "refreshTokenExpiresAt": "2026-12-27T08:54:24.7228163Z",
  "user": {
    "id": 5,
    "email": "ona@deploytrack.test",
    "role": "Developer",
    "createdAt": "2026-12-20T08:54:24.630327Z"
  }
}
```

</details>

<details>
<summary>Pavyzdys, 401 Unauthorized</summary>

```http
POST /api/auth/login
Content-Type: application/json

{
  "email": "ona@deploytrack.test",
  "password": "neteisingas"
}
```

```http
HTTP/1.1 401 Unauthorized
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.2",
  "title": "Unauthorized",
  "status": 401,
  "detail": "Invalid email or password.",
  "traceId": "00-1962acea0fb5b6978d970a0fbd72bbba-6907fd37488c3062-00"
}
```

</details>

#### `POST /api/auth/refresh`

Iškeičia refresh žetoną į naują žetonų porą. Panaudotas refresh žetonas atšaukiamas, todėl kiekvienas tinka tik vieną kartą. Kviesti gali: neprisijungęs naudotojas (su refresh žetonu).

| Kodas | Reikšmė |
|-------|---------|
| 200 | Grąžinama nauja žetonų pora. |
| 400 | Užklausos nepavyko perskaityti: sugadintas JSON arba netinkamas reikšmės tipas. |
| 401 | Refresh žetonas nerastas, pasibaigęs arba jau panaudotas. Pakartotinai panaudojus žetoną atšaukiami visi to naudotojo refresh žetonai. |
| 422 | Nenurodytas refresh žetonas. |

<details>
<summary>Pavyzdys, 200 OK</summary>

```http
POST /api/auth/refresh
Content-Type: application/json

{
  "refreshToken": "AZiOuf8Y/dMLB9vISlngUUhXr4rpzbIkWwBxRSvyRTzYKQnAzdDe3eXNXGNcg/cPhUBwSbzji6kagz0Faeg8cQ=="
}
```

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJ...",
  "accessTokenExpiresAt": "2026-12-20T09:09:24.7981692Z",
  "refreshToken": "PrBQRVYNrzAzqhyaKCoqJJ9Tdry0hqP6NzQoum8a...",
  "refreshTokenExpiresAt": "2026-12-27T08:54:24.7982823Z",
  "user": {
    "id": 5,
    "email": "ona@deploytrack.test",
    "role": "Developer",
    "createdAt": "2026-12-20T08:54:24.630327Z"
  }
}
```

</details>

<details>
<summary>Pavyzdys, 401 Unauthorized: tas pats refresh žetonas siunčiamas antrą kartą</summary>

```http
POST /api/auth/refresh
Content-Type: application/json

{
  "refreshToken": "AZiOuf8Y/dMLB9vISlngUUhXr4rpzbIkWwBxRSvyRTzYKQnAzdDe3eXNXGNcg/cPhUBwSbzji6kagz0Faeg8cQ=="
}
```

```http
HTTP/1.1 401 Unauthorized
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.2",
  "title": "Unauthorized",
  "status": 401,
  "detail": "The refresh token was already used. Please log in again.",
  "traceId": "00-7f72f806374bf3dbf4542891c70b4f8a-eb772773d381bdd5-00"
}
```

</details>

#### `POST /api/auth/logout`

Atšaukia nurodytą refresh žetoną ir dabartinį prieigos žetoną. Po atsijungimo tas pats prieigos žetonas nebepriimamas, nors jo galiojimas dar nesibaigė. Kviesti gali: prisijungęs naudotojas.

| Kodas | Reikšmė |
|-------|---------|
| 204 | Atsijungta. |
| 400 | Užklausos nepavyko perskaityti: sugadintas JSON arba netinkamas reikšmės tipas. |
| 401 | Nėra prieigos žetono arba jis jau atšauktas. |
| 422 | Nenurodytas refresh žetonas. |

<details>
<summary>Pavyzdys, 204 No Content</summary>

```http
POST /api/auth/logout
Authorization: Bearer <Ona žetonas>
Content-Type: application/json

{
  "refreshToken": "8keyZh/5UCWWFr5/sxPVlsldHxM9IE1xCZYbDAAZcrs2W2qEbNFgLlivIeRoiMiAy0QPlyRl3mrarlsSAL0Izg=="
}
```

```http
HTTP/1.1 204 No Content
```

</details>

<details>
<summary>Pavyzdys, 401 Unauthorized: tas pats access žetonas po atsijungimo</summary>

```http
POST /api/auth/logout
Authorization: Bearer <Ona žetonas>
Content-Type: application/json

{
  "refreshToken": "8keyZh/5UCWWFr5/sxPVlsldHxM9IE1xCZYbDAAZcrs2W2qEbNFgLlivIeRoiMiAy0QPlyRl3mrarlsSAL0Izg=="
}
```

```http
HTTP/1.1 401 Unauthorized
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.2",
  "title": "Unauthorized",
  "status": 401,
  "traceId": "00-8ce63346db1d480f90866e6cf7ed604c-bc5fdf847eca8608-00"
}
```

</details>

#### `GET /api/auth/me`

Grąžina prisijungusio naudotojo duomenis. Kviesti gali: prisijungęs naudotojas.

| Kodas | Reikšmė |
|-------|---------|
| 200 | Grąžinamas naudotojas. |
| 401 | Nėra prieigos žetono arba jis netinkamas, pasibaigęs ar atšauktas. |

<details>
<summary>Pavyzdys, 200 OK</summary>

```http
GET /api/auth/me
Authorization: Bearer <Ona (Developer) žetonas>
```

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": 5,
  "email": "ona@deploytrack.test",
  "role": "Developer",
  "createdAt": "2026-12-20T08:54:24.630327Z"
}
```

</details>

<details>
<summary>Pavyzdys, 401 Unauthorized</summary>

```http
GET /api/auth/me
```

```http
HTTP/1.1 401 Unauthorized
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.2",
  "title": "Unauthorized",
  "status": 401,
  "traceId": "00-b7c0eabfdfd5e5d766da0681349d7bf9-73391a5437b27cbf-00"
}
```

</details>

### 5.4. Projektai

#### `GET /api/projects`

Grąžina projektų sąrašą puslapiais. Parametras search filtruoja pagal pavadinimą, page ir pageSize nurodo puslapį. Kviesti gali: prisijungęs naudotojas.

| Kodas | Reikšmė |
|-------|---------|
| 200 | Grąžinamas projektų puslapis su nuorodomis į kitus puslapius. |
| 400 | Netinkami užklausos parametrai, pavyzdžiui, pageSize didesnis nei 50 arba nežinoma filtro reikšmė. |
| 401 | Nėra prieigos žetono arba jis netinkamas, pasibaigęs ar atšauktas. |

<details>
<summary>Pavyzdys, 200 OK</summary>

```http
GET /api/projects?search=service&page=1&pageSize=2
Authorization: Bearer <Jonas (Developer) žetonas>
```

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "items": [
    {
      "id": 1,
      "name": "Payments Service",
      "description": "Processes card payments, bank transfers and refunds for the online store.",
      "repositoryUrl": "https://github.com/acme-retail/payments-service",
      "logoUrl": null,
      "createdAt": "2026-03-14T08:00:00Z",
      "_links": [
        {
          "rel": "self",
          "href": "/api/projects/1",
          "method": "GET"
        },
        {
          "rel": "environments",
          "href": "/api/projects/1/environments",
          "method": "GET"
        },
        {
          "rel": "overview",
          "href": "/api/projects/1/overview",
          "method": "GET"
        },
        {
          "rel": "update",
          "href": "/api/projects/1",
          "method": "PUT"
        },
        {
          "rel": "delete",
          "href": "/api/projects/1",
          "method": "DELETE"
        }
      ]
    }
  ],
  "page": 1,
  "pageSize": 2,
  "totalCount": 1,
  "totalPages": 1,
  "_links": [
    {
      "rel": "self",
      "href": "/api/projects?search=service&page=1&pageSize=2",
      "method": "GET"
    },
    {
      "rel": "first",
      "href": "/api/projects?search=service&page=1&pageSize=2",
      "method": "GET"
    },
    {
      "rel": "last",
      "href": "/api/projects?search=service&page=1&pageSize=2",
      "method": "GET"
    },
    {
      "rel": "create",
      "href": "/api/projects",
      "method": "POST"
    }
  ]
}
```

</details>

<details>
<summary>Pavyzdys, 400 Bad Request</summary>

```http
GET /api/projects?pageSize=1000
Authorization: Bearer <Jonas (Developer) žetonas>
```

```http
HTTP/1.1 400 Bad Request
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "Bad Request",
  "status": 400,
  "errors": {
    "PageSize": [
      "The field PageSize must be between 1 and 50."
    ]
  },
  "traceId": "00-67af1956ffb934ea7f76d4042086a1b8-76345fac4c2acdb6-00"
}
```

</details>

#### `GET /api/projects/{id}`

Grąžina vieną projektą. Kviesti gali: prisijungęs naudotojas.

| Kodas | Reikšmė |
|-------|---------|
| 200 | Grąžinamas projektas. |
| 401 | Nėra prieigos žetono arba jis netinkamas, pasibaigęs ar atšauktas. |
| 404 | Projektas nerastas. |

<details>
<summary>Pavyzdys, 200 OK</summary>

```http
GET /api/projects/1
Authorization: Bearer <admin žetonas>
```

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": 1,
  "name": "Payments Service",
  "description": "Processes card payments, bank transfers and refunds for the online store.",
  "repositoryUrl": "https://github.com/acme-retail/payments-service",
  "logoUrl": null,
  "createdAt": "2026-03-14T08:00:00Z",
  "_links": [
    {
      "rel": "self",
      "href": "/api/projects/1",
      "method": "GET"
    },
    {
      "rel": "environments",
      "href": "/api/projects/1/environments",
      "method": "GET"
    },
    {
      "rel": "overview",
      "href": "/api/projects/1/overview",
      "method": "GET"
    },
    {
      "rel": "update",
      "href": "/api/projects/1",
      "method": "PUT"
    },
    {
      "rel": "delete",
      "href": "/api/projects/1",
      "method": "DELETE"
    }
  ]
}
```

</details>

<details>
<summary>Pavyzdys, 404 Not Found</summary>

```http
GET /api/projects/9999
Authorization: Bearer <admin žetonas>
```

```http
HTTP/1.1 404 Not Found
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Not Found",
  "status": 404,
  "detail": "Project 9999 was not found.",
  "traceId": "00-fc5f0b69ceecb3e9cd49dd00ef736d24-07adb681f86ad489-00"
}
```

</details>

#### `POST /api/projects`

Sukuria projektą. Kviesti gali: administratorius.

| Kodas | Reikšmė |
|-------|---------|
| 201 | Projektas sukurtas, Location antraštėje nurodytas jo adresas. |
| 400 | Užklausos nepavyko perskaityti: sugadintas JSON arba netinkamas reikšmės tipas. |
| 401 | Nėra prieigos žetono arba jis netinkamas, pasibaigęs ar atšauktas. |
| 403 | Naudotojo rolė neleidžia atlikti šio veiksmo. |
| 409 | Projektas tokiu pavadinimu jau yra. |
| 422 | Pavadinimas trumpesnis nei 2 simboliai arba neteisingas repozitorijos ar logotipo adresas. |

<details>
<summary>Pavyzdys, 201 Created</summary>

```http
POST /api/projects
Authorization: Bearer <admin žetonas>
Content-Type: application/json

{
  "name": "Billing Service",
  "description": "Sąskaitų išrašymas ir mokėjimų priminimai.",
  "repositoryUrl": "https://github.com/acme-retail/billing-service"
}
```

```http
HTTP/1.1 201 Created
Location: http://localhost:5233/api/projects/6
Content-Type: application/json

{
  "id": 6,
  "name": "Billing Service",
  "description": "Sąskaitų išrašymas ir mokėjimų priminimai.",
  "repositoryUrl": "https://github.com/acme-retail/billing-service",
  "logoUrl": null,
  "createdAt": "2026-12-20T08:54:25.0714251Z",
  "_links": [
    {
      "rel": "self",
      "href": "/api/projects/6",
      "method": "GET"
    },
    {
      "rel": "environments",
      "href": "/api/projects/6/environments",
      "method": "GET"
    },
    {
      "rel": "overview",
      "href": "/api/projects/6/overview",
      "method": "GET"
    },
    {
      "rel": "update",
      "href": "/api/projects/6",
      "method": "PUT"
    },
    {
      "rel": "delete",
      "href": "/api/projects/6",
      "method": "DELETE"
    }
  ]
}
```

</details>

<details>
<summary>Pavyzdys, 422 Unprocessable Entity</summary>

```http
POST /api/projects
Authorization: Bearer <admin žetonas>
Content-Type: application/json

{
  "name": "A",
  "repositoryUrl": "ne-adresas"
}
```

```http
HTTP/1.1 422 Unprocessable Entity
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc4918#section-11.2",
  "title": "Validation failed",
  "status": 422,
  "errors": {
    "name": [
      "The field Name must be a string with a minimum length of 2 and a maximum length of 100."
    ],
    "repositoryUrl": [
      "The RepositoryUrl field is not a valid fully-qualified http, https, or ftp URL."
    ]
  },
  "traceId": "00-3f49d22f9f1eedf5e65271fa733cbe50-eff98ac73bea8f09-00"
}
```

</details>

<details>
<summary>Pavyzdys, 400 Bad Request</summary>

```http
POST /api/projects
Authorization: Bearer <admin žetonas>
Content-Type: application/json

{ "name": 
```

```http
HTTP/1.1 400 Bad Request
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "Bad Request",
  "status": 400,
  "errors": {
    "$.name": [
      "Expected depth to be zero at the end of the JSON payload. There is an open JSON object or array that should be closed. Path: $.name | LineNumber: 0 | BytePositionInLine: 10."
    ]
  },
  "traceId": "00-2ecc208a55e7ddc483274e1c0239f094-4043b4630d6e5c67-00"
}
```

</details>

<details>
<summary>Pavyzdys, 409 Conflict</summary>

```http
POST /api/projects
Authorization: Bearer <admin žetonas>
Content-Type: application/json

{
  "name": "Payments Service"
}
```

```http
HTTP/1.1 409 Conflict
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "Conflict",
  "status": 409,
  "detail": "A project named 'Payments Service' already exists.",
  "traceId": "00-e3f38449160d98c6ff2f9348674c3361-17cfe5e4bc107302-00"
}
```

</details>

<details>
<summary>Pavyzdys, 403 Forbidden</summary>

```http
POST /api/projects
Authorization: Bearer <Jonas (Developer) žetonas>
Content-Type: application/json

{
  "name": "Kūrėjo projektas"
}
```

```http
HTTP/1.1 403 Forbidden
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.4",
  "title": "Forbidden",
  "status": 403,
  "traceId": "00-a2b886a8845726fd63a6aadd9e597e04-776e54e378b119e1-00"
}
```

</details>

#### `PUT /api/projects/{id}`

Pakeičia visus projekto laukus nauja reikšme. Kviesti gali: administratorius.

| Kodas | Reikšmė |
|-------|---------|
| 200 | Projektas atnaujintas. |
| 400 | Užklausos nepavyko perskaityti: sugadintas JSON arba netinkamas reikšmės tipas. |
| 401 | Nėra prieigos žetono arba jis netinkamas, pasibaigęs ar atšauktas. |
| 403 | Naudotojo rolė neleidžia atlikti šio veiksmo. |
| 404 | Projektas nerastas. |
| 409 | Kitas projektas jau turi tokį pavadinimą. |
| 422 | JSON perskaitytas, bet laukų reikšmės pažeidžia validacijos taisykles. |

<details>
<summary>Pavyzdys, 200 OK</summary>

```http
PUT /api/projects/6
Authorization: Bearer <admin žetonas>
Content-Type: application/json

{
  "name": "Billing Service",
  "description": "Sąskaitų išrašymas, mokėjimų priminimai ir kreditinės sąskaitos.",
  "repositoryUrl": "https://github.com/acme-retail/billing-service"
}
```

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": 6,
  "name": "Billing Service",
  "description": "Sąskaitų išrašymas, mokėjimų priminimai ir kreditinės sąskaitos.",
  "repositoryUrl": "https://github.com/acme-retail/billing-service",
  "logoUrl": null,
  "createdAt": "2026-12-20T08:54:25.071425Z",
  "_links": [
    {
      "rel": "self",
      "href": "/api/projects/6",
      "method": "GET"
    },
    {
      "rel": "environments",
      "href": "/api/projects/6/environments",
      "method": "GET"
    },
    {
      "rel": "overview",
      "href": "/api/projects/6/overview",
      "method": "GET"
    },
    {
      "rel": "update",
      "href": "/api/projects/6",
      "method": "PUT"
    },
    {
      "rel": "delete",
      "href": "/api/projects/6",
      "method": "DELETE"
    }
  ]
}
```

</details>

#### `DELETE /api/projects/{id}`

Ištrina projektą. Projektą galima ištrinti tik tada, kai jis nebeturi aplinkų. Kviesti gali: administratorius.

| Kodas | Reikšmė |
|-------|---------|
| 204 | Projektas ištrintas. |
| 401 | Nėra prieigos žetono arba jis netinkamas, pasibaigęs ar atšauktas. |
| 403 | Naudotojo rolė neleidžia atlikti šio veiksmo. |
| 404 | Projektas nerastas. |
| 409 | Projektas dar turi aplinkų, jas reikia ištrinti pirmiausia. |

<details>
<summary>Pavyzdys, 409 Conflict: projektas dar turi aplinkų</summary>

```http
DELETE /api/projects/6
Authorization: Bearer <admin žetonas>
```

```http
HTTP/1.1 409 Conflict
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "Conflict",
  "status": 409,
  "detail": "Project 6 still has environments. Delete them first.",
  "traceId": "00-e17cf29a7b18d98539546b086ec324f5-2a82c83540ea9717-00"
}
```

</details>

<details>
<summary>Pavyzdys, 204 No Content</summary>

```http
DELETE /api/projects/6
Authorization: Bearer <admin žetonas>
```

```http
HTTP/1.1 204 No Content
```

</details>

#### `GET /api/projects/{id}/overview`

Projekto apžvalga: visos projekto aplinkos ir kiekvienoje jų šiuo metu veikianti versija. Atsakymas sudaromas iš trijų esybių. Kviesti gali: prisijungęs naudotojas.

| Kodas | Reikšmė |
|-------|---------|
| 200 | Grąžinama apžvalga. |
| 401 | Nėra prieigos žetono arba jis netinkamas, pasibaigęs ar atšauktas. |
| 404 | Projektas nerastas. |

<details>
<summary>Pavyzdys, 200 OK</summary>

```http
GET /api/projects/1/overview
Authorization: Bearer <Jonas (Developer) žetonas>
```

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "projectId": 1,
  "projectName": "Payments Service",
  "environments": [
    {
      "environmentId": 1,
      "name": "Development",
      "type": "Development",
      "requiresApproval": false,
      "currentVersion": "v2.4.0-beta",
      "currentCommitSha": "5a90f3c",
      "deployedAt": "2026-10-14T16:45:00Z",
      "_links": [
        {
          "rel": "environment",
          "href": "/api/projects/1/environments/1",
          "method": "GET"
        },
        {
          "rel": "deployments",
          "href": "/api/projects/1/environments/1/deployments",
          "method": "GET"
        }
      ]
    },
    {
      "environmentId": 2,
      "name": "Testing",
      "type": "Testing",
      "requiresApproval": false,
      "currentVersion": "v2.4.0-beta",
      "currentCommitSha": "5a90f3c",
      "deployedAt": "2026-10-15T11:00:00Z",
      "_links": [
        {
          "rel": "environment",
          "href": "/api/projects/1/environments/2",
          "method": "GET"
        },
        {
          "rel": "deployments",
          "href": "/api/projects/1/environments/2/deployments",
          "method": "GET"
        }
      ]
    },
    {
      "environmentId": 3,
      "name": "Staging",
      "type": "Staging",
      "requiresApproval": false,
      "currentVersion": "v2.3.3",
      "currentCommitSha": "1b6d8e2",
      "deployedAt": "2026-10-12T09:10:00Z",
      "_links": [
        {
          "rel": "environment",
          "href": "/api/projects/1/environments/3",
          "method": "GET"
        },
        {
          "rel": "deployments",
          "href": "/api/projects/1/environments/3/deployments",
          "method": "GET"
        }
      ]
    },
    {
      "environmentId": 4,
      "name": "Production",
      "type": "Production",
      "requiresApproval": true,
      "currentVersion": "v2.3.2",
      "currentCommitSha": "e72a4f1",
      "deployedAt": "2026-10-06T06:00:00Z",
      "_links": [
        {
          "rel": "environment",
          "href": "/api/projects/1/environments/4",
          "method": "GET"
        },
        {
          "rel": "deployments",
          "href": "/api/projects/1/environments/4/deployments",
          "method": "GET"
        }
      ]
    }
  ],
  "_links": [
    {
      "rel": "self",
      "href": "/api/projects/1/overview",
      "method": "GET"
    },
    {
      "rel": "project",
      "href": "/api/projects/1",
      "method": "GET"
    },
    {
      "rel": "environments",
      "href": "/api/projects/1/environments",
      "method": "GET"
    }
  ]
}
```

</details>

### 5.5. Aplinkos

#### `GET /api/projects/{projectId}/environments`

Grąžina projekto aplinkas puslapiais. Galima filtruoti pagal tipą (type) ir pagal tai, ar reikia patvirtinimo (requiresApproval). Kviesti gali: prisijungęs naudotojas.

| Kodas | Reikšmė |
|-------|---------|
| 200 | Grąžinamas aplinkų puslapis. |
| 400 | Netinkami užklausos parametrai, pavyzdžiui, pageSize didesnis nei 50 arba nežinoma filtro reikšmė. |
| 401 | Nėra prieigos žetono arba jis netinkamas, pasibaigęs ar atšauktas. |
| 404 | Projektas nerastas. |

<details>
<summary>Pavyzdys, 200 OK</summary>

```http
GET /api/projects/1/environments?requiresApproval=true
Authorization: Bearer <Jonas (Developer) žetonas>
```

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "items": [
    {
      "id": 4,
      "projectId": 1,
      "name": "Production",
      "type": "Production",
      "url": "https://payments.example.com",
      "region": "eu-central-1",
      "color": "#EF4444",
      "requiresApproval": true,
      "_links": [
        {
          "rel": "self",
          "href": "/api/projects/1/environments/4",
          "method": "GET"
        },
        {
          "rel": "project",
          "href": "/api/projects/1",
          "method": "GET"
        },
        {
          "rel": "deployments",
          "href": "/api/projects/1/environments/4/deployments",
          "method": "GET"
        },
        {
          "rel": "update",
          "href": "/api/projects/1/environments/4",
          "method": "PUT"
        },
        {
          "rel": "delete",
          "href": "/api/projects/1/environments/4",
          "method": "DELETE"
        }
      ]
    }
  ],
  "page": 1,
  "pageSize": 10,
  "totalCount": 1,
  "totalPages": 1,
  "_links": [
    {
      "rel": "self",
      "href": "/api/projects/1/environments?requiresApproval=true&page=1&pageSize=10",
      "method": "GET"
    },
    {
      "rel": "first",
      "href": "/api/projects/1/environments?requiresApproval=true&page=1&pageSize=10",
      "method": "GET"
    },
    {
      "rel": "last",
      "href": "/api/projects/1/environments?requiresApproval=true&page=1&pageSize=10",
      "method": "GET"
    },
    {
      "rel": "create",
      "href": "/api/projects/1/environments",
      "method": "POST"
    }
  ]
}
```

</details>

#### `GET /api/projects/{projectId}/environments/{id}`

Grąžina vieną aplinką. Kviesti gali: prisijungęs naudotojas.

| Kodas | Reikšmė |
|-------|---------|
| 200 | Grąžinama aplinka. |
| 401 | Nėra prieigos žetono arba jis netinkamas, pasibaigęs ar atšauktas. |
| 404 | Projektas arba aplinka nerasta, arba aplinka priklauso kitam projektui. |

<details>
<summary>Pavyzdys, 200 OK</summary>

```http
GET /api/projects/1/environments/4
Authorization: Bearer <Jonas (Developer) žetonas>
```

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": 4,
  "projectId": 1,
  "name": "Production",
  "type": "Production",
  "url": "https://payments.example.com",
  "region": "eu-central-1",
  "color": "#EF4444",
  "requiresApproval": true,
  "_links": [
    {
      "rel": "self",
      "href": "/api/projects/1/environments/4",
      "method": "GET"
    },
    {
      "rel": "project",
      "href": "/api/projects/1",
      "method": "GET"
    },
    {
      "rel": "deployments",
      "href": "/api/projects/1/environments/4/deployments",
      "method": "GET"
    },
    {
      "rel": "update",
      "href": "/api/projects/1/environments/4",
      "method": "PUT"
    },
    {
      "rel": "delete",
      "href": "/api/projects/1/environments/4",
      "method": "DELETE"
    }
  ]
}
```

</details>

<details>
<summary>Pavyzdys, 404 Not Found: aplinka 4 priklauso projektui 1</summary>

```http
GET /api/projects/2/environments/4
Authorization: Bearer <Jonas (Developer) žetonas>
```

```http
HTTP/1.1 404 Not Found
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
  "title": "Not Found",
  "status": 404,
  "detail": "Environment 4 was not found in project 2.",
  "traceId": "00-f1c2676ecb6e80536ead22e7d90ec0e9-50efc2b2939b39c7-00"
}
```

</details>

#### `POST /api/projects/{projectId}/environments`

Sukuria aplinką projekte. Lauku requiresApproval nurodoma, ar diegimui į šią aplinką reikės patvirtinimo. Kviesti gali: administratorius.

| Kodas | Reikšmė |
|-------|---------|
| 201 | Aplinka sukurta. |
| 400 | Sugadintas JSON arba nežinomas aplinkos tipas. |
| 401 | Nėra prieigos žetono arba jis netinkamas, pasibaigęs ar atšauktas. |
| 403 | Naudotojo rolė neleidžia atlikti šio veiksmo. |
| 404 | Projektas nerastas. |
| 409 | Projektas jau turi aplinką tokiu pavadinimu. |
| 422 | Pavadinimas per trumpas, neteisingas adresas arba spalva ne #rrggbb formatu. |

<details>
<summary>Pavyzdys, 201 Created</summary>

```http
POST /api/projects/6/environments
Authorization: Bearer <admin žetonas>
Content-Type: application/json

{
  "name": "Production",
  "type": "Production",
  "url": "https://billing.acme-retail.example",
  "region": "eu-central-1",
  "color": "#c0392b",
  "requiresApproval": true
}
```

```http
HTTP/1.1 201 Created
Location: http://localhost:5233/api/projects/6/environments/15
Content-Type: application/json

{
  "id": 15,
  "projectId": 6,
  "name": "Production",
  "type": "Production",
  "url": "https://billing.acme-retail.example",
  "region": "eu-central-1",
  "color": "#c0392b",
  "requiresApproval": true,
  "_links": [
    {
      "rel": "self",
      "href": "/api/projects/6/environments/15",
      "method": "GET"
    },
    {
      "rel": "project",
      "href": "/api/projects/6",
      "method": "GET"
    },
    {
      "rel": "deployments",
      "href": "/api/projects/6/environments/15/deployments",
      "method": "GET"
    },
    {
      "rel": "update",
      "href": "/api/projects/6/environments/15",
      "method": "PUT"
    },
    {
      "rel": "delete",
      "href": "/api/projects/6/environments/15",
      "method": "DELETE"
    }
  ]
}
```

</details>

<details>
<summary>Pavyzdys, 409 Conflict</summary>

```http
POST /api/projects/6/environments
Authorization: Bearer <admin žetonas>
Content-Type: application/json

{
  "name": "Production",
  "type": "Production"
}
```

```http
HTTP/1.1 409 Conflict
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "Conflict",
  "status": 409,
  "detail": "Project 6 already has an environment named 'Production'.",
  "traceId": "00-96c5fb301d4167d04feb9e555ed6f724-41ce3fabd15ee9cd-00"
}
```

</details>

#### `PUT /api/projects/{projectId}/environments/{id}`

Pakeičia visus aplinkos laukus nauja reikšme. Kviesti gali: administratorius.

| Kodas | Reikšmė |
|-------|---------|
| 200 | Aplinka atnaujinta. |
| 400 | Sugadintas JSON arba nežinomas aplinkos tipas. |
| 401 | Nėra prieigos žetono arba jis netinkamas, pasibaigęs ar atšauktas. |
| 403 | Naudotojo rolė neleidžia atlikti šio veiksmo. |
| 404 | Projektas arba aplinka nerasta. |
| 409 | Kita to paties projekto aplinka jau turi tokį pavadinimą. |
| 422 | JSON perskaitytas, bet laukų reikšmės pažeidžia validacijos taisykles. |

<details>
<summary>Pavyzdys, 200 OK</summary>

```http
PUT /api/projects/6/environments/15
Authorization: Bearer <admin žetonas>
Content-Type: application/json

{
  "name": "Production",
  "type": "Production",
  "url": "https://billing.acme-retail.example",
  "region": "eu-north-1",
  "color": "#c0392b",
  "requiresApproval": true
}
```

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": 15,
  "projectId": 6,
  "name": "Production",
  "type": "Production",
  "url": "https://billing.acme-retail.example",
  "region": "eu-north-1",
  "color": "#c0392b",
  "requiresApproval": true,
  "_links": [
    {
      "rel": "self",
      "href": "/api/projects/6/environments/15",
      "method": "GET"
    },
    {
      "rel": "project",
      "href": "/api/projects/6",
      "method": "GET"
    },
    {
      "rel": "deployments",
      "href": "/api/projects/6/environments/15/deployments",
      "method": "GET"
    },
    {
      "rel": "update",
      "href": "/api/projects/6/environments/15",
      "method": "PUT"
    },
    {
      "rel": "delete",
      "href": "/api/projects/6/environments/15",
      "method": "DELETE"
    }
  ]
}
```

</details>

#### `DELETE /api/projects/{projectId}/environments/{id}`

Ištrina aplinką. Aplinką galima ištrinti tik tada, kai joje nebėra diegimų. Kviesti gali: administratorius.

| Kodas | Reikšmė |
|-------|---------|
| 204 | Aplinka ištrinta. |
| 401 | Nėra prieigos žetono arba jis netinkamas, pasibaigęs ar atšauktas. |
| 403 | Naudotojo rolė neleidžia atlikti šio veiksmo. |
| 404 | Projektas arba aplinka nerasta. |
| 409 | Aplinkoje dar yra diegimų. |

<details>
<summary>Pavyzdys, 409 Conflict: aplinkoje dar yra diegimų</summary>

```http
DELETE /api/projects/6/environments/15
Authorization: Bearer <admin žetonas>
```

```http
HTTP/1.1 409 Conflict
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "Conflict",
  "status": 409,
  "detail": "Environment 15 still has deployments. Delete them first.",
  "traceId": "00-ea75f283461a46d17536e9f1dd9dce3d-00c89326aae8c6bd-00"
}
```

</details>

<details>
<summary>Pavyzdys, 204 No Content</summary>

```http
DELETE /api/projects/6/environments/15
Authorization: Bearer <admin žetonas>
```

```http
HTTP/1.1 204 No Content
```

</details>

### 5.6. Diegimai

#### `GET /api/projects/{projectId}/environments/{environmentId}/deployments`

Grąžina aplinkos diegimų istoriją puslapiais, naujausi pirmi. Galima filtruoti pagal būseną (status) ir laikotarpį (from, to). Kviesti gali: prisijungęs naudotojas.

| Kodas | Reikšmė |
|-------|---------|
| 200 | Grąžinamas diegimų puslapis. |
| 400 | Netinkami užklausos parametrai, pavyzdžiui, pageSize didesnis nei 50 arba nežinoma filtro reikšmė. |
| 401 | Nėra prieigos žetono arba jis netinkamas, pasibaigęs ar atšauktas. |
| 404 | Projektas arba aplinka nerasta, arba aplinka priklauso kitam projektui. |

<details>
<summary>Pavyzdys, 200 OK</summary>

```http
GET /api/projects/1/environments/4/deployments?status=Succeeded&page=1&pageSize=2
Authorization: Bearer <Jonas (Developer) žetonas>
```

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "items": [
    {
      "id": 19,
      "projectId": 1,
      "environmentId": 4,
      "version": "v2.3.2",
      "commitSha": "e72a4f1",
      "status": "Succeeded",
      "releaseNotes": "Released after the freeze ended.",
      "deployedAt": "2026-10-06T06:00:00Z",
      "createdByUserId": 3,
      "createdByEmail": "jonas@deploytrack.test",
      "_links": [
        {
          "rel": "self",
          "href": "/api/projects/1/environments/4/deployments/19",
          "method": "GET"
        },
        {
          "rel": "environment",
          "href": "/api/projects/1/environments/4",
          "method": "GET"
        },
        {
          "rel": "project",
          "href": "/api/projects/1",
          "method": "GET"
        }
      ]
    },
    {
      "id": 17,
      "projectId": 1,
      "environmentId": 4,
      "version": "v2.3.1",
      "commitSha": "8d1e07c",
      "status": "Succeeded",
      "releaseNotes": "Hotfix for duplicate charges.",
      "deployedAt": "2026-09-18T06:00:00Z",
      "createdByUserId": 3,
      "createdByEmail": "jonas@deploytrack.test",
      "_links": [
        {
          "rel": "self",
          "href": "/api/projects/1/environments/4/deployments/17",
          "method": "GET"
        },
        {
          "rel": "environment",
          "href": "/api/projects/1/environments/4",
          "method": "GET"
        },
        {
          "rel": "project",
          "href": "/api/projects/1",
          "method": "GET"
        }
      ]
    }
  ],
  "page": 1,
  "pageSize": 2,
  "totalCount": 3,
  "totalPages": 2,
  "_links": [
    {
      "rel": "self",
      "href": "/api/projects/1/environments/4/deployments?status=Succeeded&page=1&pageSize=2",
      "method": "GET"
    },
    {
      "rel": "first",
      "href": "/api/projects/1/environments/4/deployments?status=Succeeded&page=1&pageSize=2",
      "method": "GET"
    },
    {
      "rel": "next",
      "href": "/api/projects/1/environments/4/deployments?status=Succeeded&page=2&pageSize=2",
      "method": "GET"
    },
    {
      "rel": "last",
      "href": "/api/projects/1/environments/4/deployments?status=Succeeded&page=2&pageSize=2",
      "method": "GET"
    },
    {
      "rel": "create",
      "href": "/api/projects/1/environments/4/deployments",
      "method": "POST"
    }
  ]
}
```

</details>

<details>
<summary>Pavyzdys, 400 Bad Request</summary>

```http
GET /api/projects/1/environments/4/deployments?status=Blogas
Authorization: Bearer <Jonas (Developer) žetonas>
```

```http
HTTP/1.1 400 Bad Request
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
  "title": "Bad Request",
  "status": 400,
  "errors": {
    "Status": [
      "The value 'Blogas' is not valid for Status."
    ]
  },
  "traceId": "00-2d7faae2eaf251102170c99c7cc03af1-fea2a0bf2e395400-00"
}
```

</details>

#### `GET /api/projects/{projectId}/environments/{environmentId}/deployments/{id}`

Grąžina vieną diegimą. Nuorodų sąraše _links yra tik tie veiksmai, kuriuos prisijungęs naudotojas gali atlikti su šiuo diegimu jo dabartinėje būsenoje. Kviesti gali: prisijungęs naudotojas.

| Kodas | Reikšmė |
|-------|---------|
| 200 | Grąžinamas diegimas. |
| 401 | Nėra prieigos žetono arba jis netinkamas, pasibaigęs ar atšauktas. |
| 404 | Diegimas nerastas arba nepriklauso nurodytai aplinkai. |

<details>
<summary>Pavyzdys, 200 OK</summary>

```http
GET /api/projects/1/environments/4/deployments/20
Authorization: Bearer <manager (ReleaseManager) žetonas>
```

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": 20,
  "projectId": 1,
  "environmentId": 4,
  "version": "v2.3.3",
  "commitSha": "1b6d8e2",
  "status": "PendingApproval",
  "releaseNotes": "Refund rounding fix. Needs approval from the release manager.",
  "deployedAt": "2026-10-17T12:00:00Z",
  "createdByUserId": 4,
  "createdByEmail": "egle@deploytrack.test",
  "_links": [
    {
      "rel": "self",
      "href": "/api/projects/1/environments/4/deployments/20",
      "method": "GET"
    },
    {
      "rel": "environment",
      "href": "/api/projects/1/environments/4",
      "method": "GET"
    },
    {
      "rel": "project",
      "href": "/api/projects/1",
      "method": "GET"
    },
    {
      "rel": "approve",
      "href": "/api/projects/1/environments/4/deployments/20/approve",
      "method": "POST"
    },
    {
      "rel": "reject",
      "href": "/api/projects/1/environments/4/deployments/20/reject",
      "method": "POST"
    },
    {
      "rel": "cancel",
      "href": "/api/projects/1/environments/4/deployments/20/cancel",
      "method": "POST"
    }
  ]
}
```

</details>

#### `POST /api/projects/{projectId}/environments/{environmentId}/deployments`

Užregistruoja diegimą. Būseną nustato serveris: į aplinką, kuriai reikia patvirtinimo, diegimas patenka kaip PendingApproval, į kitas kaip Approved. Autorius imamas iš prieigos žetono. Kviesti gali: prisijungęs naudotojas.

| Kodas | Reikšmė |
|-------|---------|
| 201 | Diegimas užregistruotas. |
| 400 | Užklausos nepavyko perskaityti: sugadintas JSON arba netinkamas reikšmės tipas. |
| 401 | Nėra prieigos žetono arba jis netinkamas, pasibaigęs ar atšauktas. |
| 404 | Projektas arba aplinka nerasta. |
| 422 | Versija ne vX.Y.Z formatu arba commit SHA nėra 7 iki 40 šešioliktainių simbolių. |

<details>
<summary>Pavyzdys, 201 Created</summary>

```http
POST /api/projects/6/environments/15/deployments
Authorization: Bearer <Jonas (Developer) žetonas>
Content-Type: application/json

{
  "version": "v1.0.0",
  "commitSha": "3f9c2ab",
  "releaseNotes": "Pirmoji versija."
}
```

```http
HTTP/1.1 201 Created
Location: http://localhost:5233/api/projects/6/environments/15/deployments/49
Content-Type: application/json

{
  "id": 49,
  "projectId": 6,
  "environmentId": 15,
  "version": "v1.0.0",
  "commitSha": "3f9c2ab",
  "status": "PendingApproval",
  "releaseNotes": "Pirmoji versija.",
  "deployedAt": "2026-12-20T08:54:25.2744252Z",
  "createdByUserId": 3,
  "createdByEmail": "jonas@deploytrack.test",
  "_links": [
    {
      "rel": "self",
      "href": "/api/projects/6/environments/15/deployments/49",
      "method": "GET"
    },
    {
      "rel": "environment",
      "href": "/api/projects/6/environments/15",
      "method": "GET"
    },
    {
      "rel": "project",
      "href": "/api/projects/6",
      "method": "GET"
    },
    {
      "rel": "update",
      "href": "/api/projects/6/environments/15/deployments/49",
      "method": "PUT"
    },
    {
      "rel": "delete",
      "href": "/api/projects/6/environments/15/deployments/49",
      "method": "DELETE"
    }
  ]
}
```

</details>

<details>
<summary>Pavyzdys, 422 Unprocessable Entity</summary>

```http
POST /api/projects/6/environments/15/deployments
Authorization: Bearer <Jonas (Developer) žetonas>
Content-Type: application/json

{
  "version": "2.4",
  "commitSha": "xyz"
}
```

```http
HTTP/1.1 422 Unprocessable Entity
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc4918#section-11.2",
  "title": "Validation failed",
  "status": 422,
  "errors": {
    "version": [
      "Version must look like 1.2.3 or v1.2.3, optionally with a suffix like -beta."
    ],
    "commitSha": [
      "Commit SHA must be 7 to 40 hexadecimal characters."
    ]
  },
  "traceId": "00-5a60b3452ab2d04e78299b126d2c00ee-b9de2ffea8f40635-00"
}
```

</details>

<details>
<summary>Pavyzdys, 201 Created</summary>

```http
POST /api/projects/6/environments/15/deployments
Authorization: Bearer <Jonas (Developer) žetonas>
Content-Type: application/json

{
  "version": "v1.1.0",
  "commitSha": "b72e910"
}
```

```http
HTTP/1.1 201 Created
Location: http://localhost:5233/api/projects/6/environments/15/deployments/50
Content-Type: application/json

{
  "id": 50,
  "projectId": 6,
  "environmentId": 15,
  "version": "v1.1.0",
  "commitSha": "b72e910",
  "status": "PendingApproval",
  "releaseNotes": null,
  "deployedAt": "2026-12-20T08:54:25.4037667Z",
  "createdByUserId": 3,
  "createdByEmail": "jonas@deploytrack.test",
  "_links": [
    {
      "rel": "self",
      "href": "/api/projects/6/environments/15/deployments/50",
      "method": "GET"
    },
    {
      "rel": "environment",
      "href": "/api/projects/6/environments/15",
      "method": "GET"
    },
    {
      "rel": "project",
      "href": "/api/projects/6",
      "method": "GET"
    },
    {
      "rel": "update",
      "href": "/api/projects/6/environments/15/deployments/50",
      "method": "PUT"
    },
    {
      "rel": "delete",
      "href": "/api/projects/6/environments/15/deployments/50",
      "method": "DELETE"
    }
  ]
}
```

</details>

<details>
<summary>Pavyzdys, 201 Created</summary>

```http
POST /api/projects/6/environments/15/deployments
Authorization: Bearer <Jonas (Developer) žetonas>
Content-Type: application/json

{
  "version": "v1.2.0",
  "commitSha": "c0ffee1"
}
```

```http
HTTP/1.1 201 Created
Location: http://localhost:5233/api/projects/6/environments/15/deployments/51
Content-Type: application/json

{
  "id": 51,
  "projectId": 6,
  "environmentId": 15,
  "version": "v1.2.0",
  "commitSha": "c0ffee1",
  "status": "PendingApproval",
  "releaseNotes": null,
  "deployedAt": "2026-12-20T08:54:25.4245565Z",
  "createdByUserId": 3,
  "createdByEmail": "jonas@deploytrack.test",
  "_links": [
    {
      "rel": "self",
      "href": "/api/projects/6/environments/15/deployments/51",
      "method": "GET"
    },
    {
      "rel": "environment",
      "href": "/api/projects/6/environments/15",
      "method": "GET"
    },
    {
      "rel": "project",
      "href": "/api/projects/6",
      "method": "GET"
    },
    {
      "rel": "update",
      "href": "/api/projects/6/environments/15/deployments/51",
      "method": "PUT"
    },
    {
      "rel": "delete",
      "href": "/api/projects/6/environments/15/deployments/51",
      "method": "DELETE"
    }
  ]
}
```

</details>

#### `PUT /api/projects/{projectId}/environments/{environmentId}/deployments/{id}`

Pakeičia diegimo versiją, commit SHA ir išleidimo aprašą. Kūrėjas gali keisti tik savo diegimą, kol jis dar neįvykdytas. Kviesti gali: diegimo autorius, administratorius.

| Kodas | Reikšmė |
|-------|---------|
| 200 | Diegimas atnaujintas. |
| 400 | Užklausos nepavyko perskaityti: sugadintas JSON arba netinkamas reikšmės tipas. |
| 401 | Nėra prieigos žetono arba jis netinkamas, pasibaigęs ar atšauktas. |
| 403 | Diegimą užregistravo kitas naudotojas. |
| 404 | Diegimas nerastas. |
| 409 | Diegimas jau įvykdytas, todėl jo keisti nebegalima. |
| 422 | JSON perskaitytas, bet laukų reikšmės pažeidžia validacijos taisykles. |

<details>
<summary>Pavyzdys, 200 OK</summary>

```http
PUT /api/projects/6/environments/15/deployments/49
Authorization: Bearer <Jonas (Developer) žetonas>
Content-Type: application/json

{
  "version": "v1.0.1",
  "commitSha": "8d41e07",
  "releaseNotes": "Pirmoji versija su pataisytu PVM skaičiavimu."
}
```

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": 49,
  "projectId": 6,
  "environmentId": 15,
  "version": "v1.0.1",
  "commitSha": "8d41e07",
  "status": "PendingApproval",
  "releaseNotes": "Pirmoji versija su pataisytu PVM skaičiavimu.",
  "deployedAt": "2026-12-20T08:54:25.274425Z",
  "createdByUserId": 3,
  "createdByEmail": "jonas@deploytrack.test",
  "_links": [
    {
      "rel": "self",
      "href": "/api/projects/6/environments/15/deployments/49",
      "method": "GET"
    },
    {
      "rel": "environment",
      "href": "/api/projects/6/environments/15",
      "method": "GET"
    },
    {
      "rel": "project",
      "href": "/api/projects/6",
      "method": "GET"
    },
    {
      "rel": "update",
      "href": "/api/projects/6/environments/15/deployments/49",
      "method": "PUT"
    },
    {
      "rel": "delete",
      "href": "/api/projects/6/environments/15/deployments/49",
      "method": "DELETE"
    }
  ]
}
```

</details>

<details>
<summary>Pavyzdys, 403 Forbidden</summary>

```http
PUT /api/projects/6/environments/15/deployments/49
Authorization: Bearer <Eglė (Developer) žetonas>
Content-Type: application/json

{
  "version": "v9.9.9",
  "commitSha": "abcdef1"
}
```

```http
HTTP/1.1 403 Forbidden
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.4",
  "title": "Forbidden",
  "status": 403,
  "detail": "You can only change deployments you registered.",
  "traceId": "00-66ecfbe0a8f683953054dbd3fe688a76-44a935af8c6c3a37-00"
}
```

</details>

<details>
<summary>Pavyzdys, 409 Conflict: diegimas jau įvykdytas</summary>

```http
PUT /api/projects/6/environments/15/deployments/49
Authorization: Bearer <Jonas (Developer) žetonas>
Content-Type: application/json

{
  "version": "v1.0.2",
  "commitSha": "8d41e07"
}
```

```http
HTTP/1.1 409 Conflict
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "Conflict",
  "status": 409,
  "detail": "A deployment with status Succeeded can no longer be changed.",
  "traceId": "00-1584a3da2682a39865af71c32e909383-3312ff5fed08ad4e-00"
}
```

</details>

#### `DELETE /api/projects/{projectId}/environments/{environmentId}/deployments/{id}`

Ištrina diegimą. Kūrėjas gali ištrinti tik savo dar neįvykdytą diegimą, administratorius bet kurį. Kviesti gali: diegimo autorius, administratorius.

| Kodas | Reikšmė |
|-------|---------|
| 204 | Diegimas ištrintas. |
| 401 | Nėra prieigos žetono arba jis netinkamas, pasibaigęs ar atšauktas. |
| 403 | Diegimą užregistravo kitas naudotojas. |
| 404 | Diegimas nerastas. |
| 409 | Kūrėjo diegimas jau įvykdytas. |

<details>
<summary>Pavyzdys, 403 Forbidden</summary>

```http
DELETE /api/projects/6/environments/15/deployments/50
Authorization: Bearer <Eglė (Developer) žetonas>
```

```http
HTTP/1.1 403 Forbidden
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.4",
  "title": "Forbidden",
  "status": 403,
  "detail": "You can only change deployments you registered.",
  "traceId": "00-5b7859a4c66c921ae3e2bdde70ee7682-c44f11a4c63f5087-00"
}
```

</details>

<details>
<summary>Pavyzdys, 204 No Content</summary>

```http
DELETE /api/projects/6/environments/15/deployments/50
Authorization: Bearer <admin žetonas>
```

```http
HTTP/1.1 204 No Content
```

</details>

#### `POST /api/projects/{projectId}/environments/{environmentId}/deployments/{id}/approve`

Patvirtina laukiantį diegimą (PendingApproval į Approved). Kviesti gali: išleidimų vadovas, administratorius.

| Kodas | Reikšmė |
|-------|---------|
| 200 | Diegimas patvirtintas. |
| 401 | Nėra prieigos žetono arba jis netinkamas, pasibaigęs ar atšauktas. |
| 403 | Kūrėjas negali tvirtinti diegimų. |
| 404 | Diegimas nerastas. |
| 409 | Diegimas nebelaukia patvirtinimo. |

<details>
<summary>Pavyzdys, 403 Forbidden</summary>

```http
POST /api/projects/6/environments/15/deployments/49/approve
Authorization: Bearer <Jonas (Developer) žetonas>
```

```http
HTTP/1.1 403 Forbidden
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.4",
  "title": "Forbidden",
  "status": 403,
  "traceId": "00-99ea1c325d855c34b7b7875fd5d96d91-8b413e936899f737-00"
}
```

</details>

<details>
<summary>Pavyzdys, 200 OK</summary>

```http
POST /api/projects/6/environments/15/deployments/49/approve
Authorization: Bearer <manager (ReleaseManager) žetonas>
```

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": 49,
  "projectId": 6,
  "environmentId": 15,
  "version": "v1.0.1",
  "commitSha": "8d41e07",
  "status": "Approved",
  "releaseNotes": "Pirmoji versija su pataisytu PVM skaičiavimu.",
  "deployedAt": "2026-12-20T08:54:25.274425Z",
  "createdByUserId": 3,
  "createdByEmail": "jonas@deploytrack.test",
  "_links": [
    {
      "rel": "self",
      "href": "/api/projects/6/environments/15/deployments/49",
      "method": "GET"
    },
    {
      "rel": "environment",
      "href": "/api/projects/6/environments/15",
      "method": "GET"
    },
    {
      "rel": "project",
      "href": "/api/projects/6",
      "method": "GET"
    },
    {
      "rel": "cancel",
      "href": "/api/projects/6/environments/15/deployments/49/cancel",
      "method": "POST"
    }
  ]
}
```

</details>

<details>
<summary>Pavyzdys, 409 Conflict</summary>

```http
POST /api/projects/6/environments/15/deployments/49/approve
Authorization: Bearer <manager (ReleaseManager) žetonas>
```

```http
HTTP/1.1 409 Conflict
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "Conflict",
  "status": 409,
  "detail": "A deployment with status Approved cannot be changed to Approved.",
  "traceId": "00-308f97d7f76f6883722a564830a7f9e3-8311b1c9f0683c09-00"
}
```

</details>

#### `POST /api/projects/{projectId}/environments/{environmentId}/deployments/{id}/reject`

Atmeta laukiantį diegimą (PendingApproval į Rejected). Kviesti gali: išleidimų vadovas, administratorius.

| Kodas | Reikšmė |
|-------|---------|
| 200 | Diegimas atmestas. |
| 401 | Nėra prieigos žetono arba jis netinkamas, pasibaigęs ar atšauktas. |
| 403 | Kūrėjas negali atmesti diegimų. |
| 404 | Diegimas nerastas. |
| 409 | Diegimas nebelaukia patvirtinimo. |

<details>
<summary>Pavyzdys, 200 OK</summary>

```http
POST /api/projects/6/environments/15/deployments/50/reject
Authorization: Bearer <manager (ReleaseManager) žetonas>
```

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": 50,
  "projectId": 6,
  "environmentId": 15,
  "version": "v1.1.0",
  "commitSha": "b72e910",
  "status": "Rejected",
  "releaseNotes": null,
  "deployedAt": "2026-12-20T08:54:25.403766Z",
  "createdByUserId": 3,
  "createdByEmail": "jonas@deploytrack.test",
  "_links": [
    {
      "rel": "self",
      "href": "/api/projects/6/environments/15/deployments/50",
      "method": "GET"
    },
    {
      "rel": "environment",
      "href": "/api/projects/6/environments/15",
      "method": "GET"
    },
    {
      "rel": "project",
      "href": "/api/projects/6",
      "method": "GET"
    }
  ]
}
```

</details>

#### `POST /api/projects/{projectId}/environments/{environmentId}/deployments/{id}/cancel`

Atšaukia dar neprasidėjusį diegimą (PendingApproval arba Approved į Cancelled). Kviesti gali: išleidimų vadovas, administratorius.

| Kodas | Reikšmė |
|-------|---------|
| 200 | Diegimas atšauktas. |
| 401 | Nėra prieigos žetono arba jis netinkamas, pasibaigęs ar atšauktas. |
| 403 | Kūrėjas negali atšaukti diegimų. |
| 404 | Diegimas nerastas. |
| 409 | Diegimas jau prasidėjo arba baigtas. |

<details>
<summary>Pavyzdys, 200 OK</summary>

```http
POST /api/projects/6/environments/15/deployments/51/cancel
Authorization: Bearer <manager (ReleaseManager) žetonas>
```

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": 51,
  "projectId": 6,
  "environmentId": 15,
  "version": "v1.2.0",
  "commitSha": "c0ffee1",
  "status": "Cancelled",
  "releaseNotes": null,
  "deployedAt": "2026-12-20T08:54:25.424556Z",
  "createdByUserId": 3,
  "createdByEmail": "jonas@deploytrack.test",
  "_links": [
    {
      "rel": "self",
      "href": "/api/projects/6/environments/15/deployments/51",
      "method": "GET"
    },
    {
      "rel": "environment",
      "href": "/api/projects/6/environments/15",
      "method": "GET"
    },
    {
      "rel": "project",
      "href": "/api/projects/6",
      "method": "GET"
    }
  ]
}
```

</details>

#### `POST /api/projects/{projectId}/environments/{environmentId}/deployments/{id}/complete`

Pažymi patvirtinto diegimo rezultatą: Succeeded arba Failed. Kviesti gali: diegimo autorius, administratorius.

| Kodas | Reikšmė |
|-------|---------|
| 200 | Rezultatas išsaugotas. |
| 400 | Sugadintas JSON arba nežinoma result reikšmė. |
| 401 | Nėra prieigos žetono arba jis netinkamas, pasibaigęs ar atšauktas. |
| 403 | Rezultatą gali pažymėti tik diegimo autorius arba administratorius. |
| 404 | Diegimas nerastas. |
| 409 | Diegimas dar nepatvirtintas arba jau baigtas. |
| 422 | Nenurodytas laukas result. |

<details>
<summary>Pavyzdys, 200 OK</summary>

```http
POST /api/projects/6/environments/15/deployments/49/complete
Authorization: Bearer <Jonas (Developer) žetonas>
Content-Type: application/json

{
  "result": "Succeeded"
}
```

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": 49,
  "projectId": 6,
  "environmentId": 15,
  "version": "v1.0.1",
  "commitSha": "8d41e07",
  "status": "Succeeded",
  "releaseNotes": "Pirmoji versija su pataisytu PVM skaičiavimu.",
  "deployedAt": "2026-12-20T08:54:25.274425Z",
  "createdByUserId": 3,
  "createdByEmail": "jonas@deploytrack.test",
  "_links": [
    {
      "rel": "self",
      "href": "/api/projects/6/environments/15/deployments/49",
      "method": "GET"
    },
    {
      "rel": "environment",
      "href": "/api/projects/6/environments/15",
      "method": "GET"
    },
    {
      "rel": "project",
      "href": "/api/projects/6",
      "method": "GET"
    }
  ]
}
```

</details>

<details>
<summary>Pavyzdys, 409 Conflict: diegimas dar nepatvirtintas</summary>

```http
POST /api/projects/6/environments/15/deployments/50/complete
Authorization: Bearer <Jonas (Developer) žetonas>
Content-Type: application/json

{
  "result": "Succeeded"
}
```

```http
HTTP/1.1 409 Conflict
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "Conflict",
  "status": 409,
  "detail": "A deployment with status PendingApproval cannot be changed to Succeeded.",
  "traceId": "00-c2bb8cf842529d5a15abd6aaa225f64a-e9c2478353228fa7-00"
}
```

</details>

### 5.7. Naudotojai

#### `GET /api/users`

Grąžina visų naudotojų sąrašą. Kviesti gali: administratorius.

| Kodas | Reikšmė |
|-------|---------|
| 200 | Grąžinamas naudotojų sąrašas. |
| 401 | Nėra prieigos žetono arba jis netinkamas, pasibaigęs ar atšauktas. |
| 403 | Naudotojo rolė neleidžia atlikti šio veiksmo. |

<details>
<summary>Pavyzdys, 200 OK</summary>

```http
GET /api/users
Authorization: Bearer <admin žetonas>
```

```http
HTTP/1.1 200 OK
Content-Type: application/json

[
  {
    "id": 1,
    "email": "admin@deploytrack.test",
    "role": "Admin",
    "createdAt": "2026-12-20T08:54:23.370371Z"
  },
  {
    "id": 2,
    "email": "manager@deploytrack.test",
    "role": "ReleaseManager",
    "createdAt": "2026-12-20T08:54:23.404857Z"
  },
  {
    "id": 3,
    "email": "jonas@deploytrack.test",
    "role": "Developer",
    "createdAt": "2026-12-20T08:54:23.439183Z"
  },
  {
    "id": 4,
    "email": "egle@deploytrack.test",
    "role": "Developer",
    "createdAt": "2026-12-20T08:54:23.473514Z"
  },
  {
    "id": 5,
    "email": "ona@deploytrack.test",
    "role": "Developer",
    "createdAt": "2026-12-20T08:54:24.630327Z"
  }
]
```

</details>

<details>
<summary>Pavyzdys, 403 Forbidden</summary>

```http
GET /api/users
Authorization: Bearer <Jonas (Developer) žetonas>
```

```http
HTTP/1.1 403 Forbidden
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.4",
  "title": "Forbidden",
  "status": 403,
  "traceId": "00-871757c3265c950b5c14ebaeb30ddac6-a667c7aa63aa88db-00"
}
```

</details>

#### `PUT /api/users/{id}/role`

Pakeičia naudotojo rolę. Kviesti gali: administratorius.

| Kodas | Reikšmė |
|-------|---------|
| 200 | Rolė pakeista. |
| 400 | Sugadintas JSON arba nežinoma rolė. |
| 401 | Nėra prieigos žetono arba jis netinkamas, pasibaigęs ar atšauktas. |
| 403 | Naudotojo rolė neleidžia atlikti šio veiksmo. |
| 404 | Naudotojas nerastas. |
| 409 | Administratorius negali pakeisti savo paties rolės, kad sistemoje visada liktų administratorius. |
| 422 | Nenurodyta rolė. |

<details>
<summary>Pavyzdys, 200 OK</summary>

```http
PUT /api/users/5/role
Authorization: Bearer <admin žetonas>
Content-Type: application/json

{
  "role": "ReleaseManager"
}
```

```http
HTTP/1.1 200 OK
Content-Type: application/json

{
  "id": 5,
  "email": "ona@deploytrack.test",
  "role": "ReleaseManager",
  "createdAt": "2026-12-20T08:54:24.630327Z"
}
```

</details>

<details>
<summary>Pavyzdys, 409 Conflict: administratorius bando keisti savo rolę</summary>

```http
PUT /api/users/1/role
Authorization: Bearer <admin žetonas>
Content-Type: application/json

{
  "role": "Developer"
}
```

```http
HTTP/1.1 409 Conflict
Content-Type: application/problem+json

{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
  "title": "Conflict",
  "status": 409,
  "detail": "You cannot change your own role.",
  "traceId": "00-2fbf21199da91aa7a9039d6ac8dead5e-6eb7af6056a69ad8-00"
}
```

</details>

## 6. Paleidimas

Reikia .NET 10 SDK, Node.js 22 ar naujesnio ir Docker Desktop.

JWT žetonai pasirašomi slaptu raktu, kuris repozitorijoje nelaikomas. Lokaliai jis vieną
kartą įrašomas į .NET user-secrets. Raktas turi būti bent 32 simbolių:

```bash
dotnet user-secrets set Jwt:Key "<ilga atsitiktinė eilutė>" --project DeployTrack.Api
```

Debesyje tas pats nustatymas perduodamas aplinkos kintamuoju `Jwt__Key`.

Duomenų bazė ir API:

```bash
docker compose up -d
dotnet run --project DeployTrack.Api
```

Pirmą kartą paleista API sukuria lenteles ir užpildo jas demonstraciniais duomenimis:
4 naudotojais, 5 projektais, 14 aplinkų ir 48 diegimais.

| Naudotojas | Rolė |
|------------|------|
| admin@deploytrack.test | Admin |
| manager@deploytrack.test | ReleaseManager |
| jonas@deploytrack.test | Developer |
| egle@deploytrack.test | Developer |

Visų demonstracinių naudotojų slaptažodis nurodytas `appsettings.json` nustatyme
`DemoUsers:Password`. Debesyje jis keičiamas aplinkos kintamuoju `DemoUsers__Password`.

* API: http://localhost:5233/api/projects
* OpenAPI dokumentas: http://localhost:5233/openapi/v1.json
* Scalar: http://localhost:5233/scalar. Apsaugotiems metodams į Authentication lauką
  įklijuojamas `accessToken` iš `POST /api/auth/login` atsakymo.

Pradinius duomenis grąžina duomenų bazės ištrynimas ir API paleidimas iš naujo:

```bash
dotnet tool restore
dotnet dotnet-ef database drop -f --project DeployTrack.Api
dotnet run --project DeployTrack.Api
```

### 6.1. Kliento pusės aplikacija

Aplikacija yra `web` aplanke. Prieš ją paleidžiant turi veikti API.

```bash
cd web
npm install
npm run dev
```

Aplikacija atsidaro adresu http://localhost:5173. API adresą nurodo aplinkos kintamasis
`VITE_API_URL` (pagal nutylėjimą `http://localhost:5233`). Jis įrašomas į aplikaciją jos
surinkimo metu, todėl talpinant debesyje nustatomas prieš `npm run build`. API priima
užklausas tik iš adresų, nurodytų nustatyme `Cors:AllowedOrigins`.

* `npm run build` sukuria talpinimui skirtą versiją `web/dist` aplanke.
* `npm run lint` patikrina kodą su oxlint.

### 6.2. Postman

`postman/DeployTrack.postman_collection.json` importuojamas į Postman ir paleidžiamas per
Collection Runner arba komandine eilute:

```bash
postman collection run postman/DeployTrack.postman_collection.json
```

Rinkinyje yra 70 užklausų šešiuose aplankuose. Kiekviena užklausa tikrina atsakymo kodą,
o dauguma ir atsakymo turinį.

0. **Login as demo users.** Prisijungia kiekvienu demonstraciniu naudotoju ir išsaugo
   žetonus rinkinio kintamuosiuose.
1. **All 15 methods.** Sukuria projektą, aplinką ir diegimą, iškviečia visus 15 CRUD metodų
   ir sukurtus įrašus ištrina, todėl rinkinį galima leisti pakartotinai.
2. **Composite resource.** Projekto apžvalga.
3. **Error cases.** 400, 404, 409 ir 422 atsakymai.
4. **Authentication.** Registracija, prisijungimas, žetono atnaujinimas, pakartotinai
   panaudoto refresh žetono atmetimas, atsijungimas ir 401 atsakymai.
5. **Roles and deployment workflow.** 403 atsakymai kitoms rolėms ir svetimiems diegimams,
   diegimo patvirtinimas, atmetimas, atšaukimas ir užbaigimas, 409 netinkamai būsenai.

## 7. Išvados

1. Sukurta diegimų sekimo sistema DeployTrack. Ją sudaro ASP.NET Core REST API su 27
   metodais, PostgreSQL duomenų bazė ir React aplikacija. Trys taikomosios srities objektai
   (projektas, aplinka, diegimas) sudaro hierarchiją, ir ta pati hierarchija atsispindi API
   keliuose. API atitinka trečią Richardsono brandos modelio lygį: atsakymuose yra `_links`,
   o diegimo nuorodos priklauso nuo naudotojo rolės ir diegimo būsenos. Aplikacija iš jų
   sprendžia, kuriuos mygtukus rodyti, ir pati teisių taisyklių nekartoja.
2. Autorizacija tikrinama dviem lygiais. `[Authorize(Roles = ...)]` atributai atmeta
   veiksmus, kurių rolė neleidžia. Servisai tikrina, ar diegimas priklauso naudotojui, nes
   to iš rolės nesužinosi: abu kūrėjai turi tą pačią rolę. Registracijos užklausoje rolės
   lauko nėra, o diegimo užklausoje nėra būsenos, todėl šių reikšmių klientas negali
   pasirinkti pats.
3. JWT prieigos žetonas galioja 15 min., todėl nutekėjęs žetonas veikia neilgai.
   Refresh žetonai keičiami kiekvieno atnaujinimo metu, o duomenų bazėje laikoma tik jų
   SHA-256 maiša. Pakartotinai panaudotas refresh žetonas atšaukia visus to naudotojo
   žetonus. Gryno JWT iki galiojimo pabaigos atšaukti neįmanoma, todėl atsijungus žetono
   `jti` įrašomas į atšauktų sąrašą ir tikrinamas kiekvienos užklausos metu. Tai nedidelė
   išimtis būsenos neturinčiam serveriui, bet be jos atsijungimas neveiktų iš karto.
4. Klaidos turi vieną formatą (RFC 9457) ir aiškius kodus. Validacijos klaidos
   atskirtos: 400, kai užklausos nepavyksta perskaityti, ir 422, kai perskaityti pavyksta,
   bet reikšmė netinka. Visos numatytos klaidos baigiasi 4xx kodu, o 500 lieka tik
   nenumatytiems gedimams. 70 Postman užklausų patikrina visus metodus ir klaidų atvejus.
5. Rašant ataskaitą paaiškėjo dvi OpenAPI dokumento klaidos. Dokumentas aprašė
   išvardijamuosius tipus skaičiais, nors API juos siunčia tekstu. Priežastis: dokumentą
   generuojanti biblioteka naudoja kitus JSON nustatymus nei valdikliai. Be to, keliems
   autentifikacijos metodams trūko 400 ir 422 kodų. Abi klaidos ištaisytos kode, o kiekvieno
   metodo kodai patikrinti realiomis užklausomis. Išvada: sugeneruotą specifikaciją verta
   tikrinti su veikiančia API, o ne pasitikėti ja aklai.
6. Sistema buvo įdiegta Azure: dvi App Service svetainės ir valdoma PostgreSQL duomenų
   bazė. Statinių svetainių paslaugos regionų politika neleido, todėl aplikacijai teko
   panaudoti antrą App Service svetainę. Diegimas atliktas rankomis iš kompiuterio. Po
   gynimo resursai ištrinti, kad nebūtų naudojami kreditai.
7. Ką būtų verta patobulinti:
   * diegimą į Azure automatizuoti GitHub Actions procesu;
   * refresh žetoną laikyti `HttpOnly` slapuke, o ne `localStorage`, kad jo nepasiektų
     svetimas JavaScript kodas;
   * būsenos veiksmus (`/approve`, `/reject`) pakeisti atskiru resursu, pavyzdžiui
     `POST .../deployments/{id}/approvals`, kad kelyje neliktų veiksmažodžių;
   * pridėti automatinius integracinius testus pačiame .NET projekte, ne tik Postman.
