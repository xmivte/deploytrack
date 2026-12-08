# DeployTrack

Diegimų sekimo sistema.

T120B165 Saityno taikomųjų programų projektavimas, KTU Informatikos fakultetas.
Viktoras Timofejevas, IFF-3/9.

## 1. Sprendžiamo uždavinio aprašymas

Kai komanda prižiūri kelis projektus ir kiekvieną jų diegia į kelias aplinkas (kūrimo,
testavimo, parengiamąją, produkcinę), pasidaro sunku atsakyti į paprastus klausimus:

* kuri versija šiuo metu veikia produkcinėje aplinkoje;
* kas ir kada ją ten įdiegė;
* ar tas diegimas su kuo nors buvo suderintas.

Atsakymai paprastai išsibarstę po CI sistemos žurnalus, pokalbių kanalus ir skaičiuokles.
Dėl to prieš kiekvieną išleidimą tenka klausinėti komandos narių. Taip pat niekas
netrukdo kūrėjui įdiegti į produkcinę aplinką be jokio patvirtinimo.

### 1.1. Sistemos paskirtis

DeployTrack skirta registruoti diegimus vienoje vietoje ir kontroliuoti, kas gali diegti į
apsaugotas aplinkas.

Sistemą sudaro dvi dalys: saityno paslauga (API), kurioje saugomi duomenys, ir internetinė
aplikacija, per kurią naudotojai su tais duomenimis dirba.

Veikimo eiga:

1. Administratorius sukuria projektą ir jo aplinkas. Aplinkai galima nurodyti, kad
   diegimui į ją reikia patvirtinimo.
2. Kūrėjas užregistruoja diegimą į pasirinktą aplinką.
3. Jei aplinkai patvirtinimo nereikia, diegimas iš karto laikomas patvirtintu. Jei reikia,
   diegimas lieka laukti.
4. Išleidimų vadovas laukiantį diegimą patvirtina arba atmeta.
5. Projekto apžvalgoje matyti, kuri versija šiuo metu veikia kiekvienoje aplinkoje.

### 1.2. Taikomosios srities objektai

Sistemoje yra trys taikomosios srities objektai. Jie susieti grandine, ryšiu vienas su
daug: vienas projektas turi daug aplinkų, o viena aplinka turi daug diegimų.

| Objektas | Ką reiškia | Laukai |
|----------|------------|--------|
| Projektas | Programinės įrangos projektas, kurio diegimai sekami | pavadinimas, aprašymas, repozitorijos adresas, logotipas, sukūrimo data |
| Aplinka | Konkretaus projekto aplinka, į kurią diegiama | pavadinimas, tipas, adresas, regionas, spalva, ar diegimui reikia patvirtinimo |
| Diegimas | Vienas įvykis, kai tam tikra versija įdiegiama į aplinką | versija, commit SHA, būsena, išleidimo aprašas, diegimo laikas, autorius |

Aplinkos tipai: kūrimo, testavimo, parengiamoji, produkcinė.

Diegimo būsenos: laukia patvirtinimo, patvirtintas, atmestas, vykdomas, sėkmingas,
nepavykęs, atšauktas.

Naudotojas nėra taikomosios srities objektas, todėl į šią grandinę neįeina. Diegimas saugo
tik jį sukūrusio naudotojo identifikatorių.

Objektų hierarchija atsispindi API keliuose:

```
GET /projects/1/environments/3/deployments
GET /projects/1/environments/3/deployments/12
```

Numatytas ir prieigos taškas, kurio atsakymas sudaromas iš kelių esybių. Projekto apžvalga
grąžina visas projekto aplinkas kartu su jose šiuo metu veikiančia versija:

```
GET /projects/1/overview
```

### 1.3. Funkciniai reikalavimai

Sistemoje numatytos trys rolės: kūrėjas, išleidimų vadovas ir administratorius.
Užsiregistravęs naudotojas gauna kūrėjo rolę, kitas roles priskiria administratorius.

Neprisijungęs naudotojas galės:

1. Peržiūrėti sistemos pristatymo puslapį.
2. Užsiregistruoti sistemoje.
3. Prisijungti prie sistemos.

Kūrėjas galės:

1. Atsijungti nuo sistemos.
2. Peržiūrėti projektų sąrašą, jį filtruoti ir puslapiuoti.
3. Peržiūrėti projekto aplinkas ir kiekvienos aplinkos diegimų istoriją.
4. Užregistruoti diegimą į aplinką, kuriai patvirtinimo nereikia.
5. Pateikti diegimą patvirtinti, kai aplinkai patvirtinimo reikia.
6. Redaguoti ir šalinti tik savo sukurtus, dar neįvykdytus diegimus.
7. Pažymėti savo patvirtintą diegimą kaip sėkmingą arba nepavykusį.
8. Peržiūrėti projekto apžvalgą su kiekvienoje aplinkoje veikiančiomis versijomis.

Išleidimų vadovas galės visa tai, ką kūrėjas, ir papildomai:

1. Patvirtinti arba atmesti diegimus į apsaugotas aplinkas.
2. Pažymėti diegimą kaip atšauktą.

Administratorius galės:

1. Kurti, redaguoti ir šalinti projektus.
2. Kurti, redaguoti ir šalinti projekto aplinkas.
3. Nustatyti, kurioms aplinkoms diegimui reikia patvirtinimo.
4. Keisti naudotojų roles.
5. Šalinti bet kuriuos diegimus.

## 2. Pasirinktų technologijų aprašymas

| Sritis | Technologija | Kodėl pasirinkta |
|--------|--------------|------------------|
| Serverio pusė | ASP.NET Core (.NET 10) Web API | Turi integruotą OpenAPI ir JWT palaikymą, modulio praktiniai užsiėmimai vedami su .NET |
| Duomenų prieiga | Entity Framework Core | Migracijos ir LINQ užklausos, kurių reikia filtravimui ir puslapiavimui |
| Duomenų bazė | PostgreSQL | Atviro kodo, gerai palaikoma debesų paslaugose |
| Kliento pusė | React su TypeScript | Komponentinis karkasas, tipai padeda išvengti klaidų |
| Autorizacija | JWT su refresh žetonais | Serveris nesaugo sesijos būsenos, tinka REST |
| API dokumentacija | OpenAPI (Swagger) | Specifikacija generuojama iš kodo, jos reikės galutinei ataskaitai |
| API testavimas | Postman | Užklausų rinkinys visiems prieigos taškams |
| Talpinimas | Azure App Service ir Azure Database for PostgreSQL | Valdomos paslaugos, nereikia prižiūrėti serverių; lokaliai duomenų bazė paleidžiama Docker konteineryje |

## 3. Diegimo diagrama

Sistema talpinama Azure debesų paslaugose:

* Aplikacija: https://deploytrack-web-v66zw.azurewebsites.net
* API: https://deploytrack-api-v66zw.azurewebsites.net
* API dokumentacija: https://deploytrack-api-v66zw.azurewebsites.net/scalar

Kliento pusės aplikacija ir API veikia dviejose Azure App Service svetainėse, kurios naudoja
tą patį B1 planą (Italy North regionas). Aplikacija yra statiniai failai, kuriuos pateikia
Node.js serveris pm2. Duomenų bazė yra Azure Database for PostgreSQL Flexible Server
(PostgreSQL 17, Poland Central regionas).

Naudotojas aplikaciją pasiekia per HTTPS. Aplikacija duomenis gauna ir keičia per DeployTrack
API, naudodama REST principus ir JSON formatą. API su duomenų baze bendrauja per Entity
Framework Core, ryšys šifruojamas SSL.

Slaptos reikšmės (JWT raktas, duomenų bazės prisijungimas, demonstracinių naudotojų
slaptažodis) nustatytos API svetainės nustatymuose ir repozitorijoje nelaikomos. Debesyje
demonstracinių naudotojų slaptažodis skiriasi nuo nurodyto `appsettings.json`.

![Sistemos DeployTrack diegimo diagrama](docs/diegimo-diagrama.png)

*1 pav. Sistemos DeployTrack diegimo diagrama*

## 4. Paleidimas

Reikia .NET 10 SDK ir Docker Desktop.

JWT žetonai pasirašomi slaptu raktu, kuris nelaikomas repozitorijoje. Lokaliai jis vieną
kartą įrašomas į .NET user-secrets (raktas turi būti bent 32 simbolių):

```bash
dotnet user-secrets set Jwt:Key "<ilga atsitiktinė eilutė>" --project DeployTrack.Api
```

Debesyje tas pats raktas nustatomas aplinkos kintamuoju `Jwt__Key`.

```bash
docker compose up -d
dotnet run --project DeployTrack.Api
```

Pirmą kartą paleidus API pati sukuria duomenų bazės lenteles ir užpildo jas
demonstraciniais duomenimis: 4 naudotojais, 5 projektais, 14 aplinkų ir 48 diegimais.

| Naudotojas | Rolė |
|------------|------|
| admin@deploytrack.test | Admin |
| manager@deploytrack.test | ReleaseManager |
| jonas@deploytrack.test | Developer |
| egle@deploytrack.test | Developer |

Visų demonstracinių naudotojų slaptažodis nurodytas `appsettings.json` nustatyme
`DemoUsers:Password`. Debesyje jis pakeičiamas aplinkos kintamuoju `DemoUsers__Password`.

* API: http://localhost:5233/api/projects
* OpenAPI specifikacija: http://localhost:5233/openapi/v1.json
* Specifikacijos peržiūra ir užklausų bandymas naršyklėje: http://localhost:5233/scalar.
  Apsaugotiems prieigos taškams į Authentication lauką įklijuojamas `accessToken` iš
  `POST /api/auth/login` atsakymo.

Norint grąžinti pradinius duomenis, duomenų bazę reikia ištrinti ir API paleisti iš naujo:

```bash
dotnet tool restore
dotnet dotnet-ef database drop -f --project DeployTrack.Api
dotnet run --project DeployTrack.Api
```

### Kliento pusės aplikacija

Aplikacija yra `web` aplanke (React, TypeScript, Vite). Reikia Node.js 22 arba naujesnės
versijos. Prieš ją paleidžiant turi veikti API.

```bash
cd web
npm install
npm run dev
```

Aplikacija atsidaro adresu http://localhost:5173. Prisijungti galima tais pačiais
demonstraciniais naudotojais.

API adresas nurodomas aplinkos kintamuoju `VITE_API_URL` (pagal nutylėjimą
`http://localhost:5233`). Jis įrašomas į aplikaciją kuriant jos versiją, todėl debesyje
nustatomas prieš `npm run build`. API priima užklausas tik iš adresų, nurodytų
`appsettings.json` nustatyme `Cors:AllowedOrigins`; debesyje jis pakeičiamas aplinkos
kintamuoju `Cors__AllowedOrigins__0`.

* `npm run build`: sukuria talpinimui skirtą versiją `web/dist` aplanke;
* `npm run lint`: patikrina kodą su oxlint.

Naudotojo sąsajos eskizai (wireframes) yra `docs/wireframes` aplanke.

### Postman

`postman/DeployTrack.postman_collection.json` importuojamas į Postman ir paleidžiamas per
Collection Runner. Užklausos pagal nutylėjimą siunčia administratoriaus žetoną, o kitų
rolių patikrinimuose žetonas nurodomas pačioje užklausoje. Rinkinį sudaro šeši aplankai:

0. **Login as demo users.** Prisijungia kiekvienu demonstraciniu naudotoju ir išsaugo jų
   žetonus rinkinio kintamuosiuose.
1. **All 15 methods.** Sukuria projektą, aplinką ir diegimą, iškviečia visus 15 metodų ir
   sukurtus įrašus ištrina, todėl rinkinį galima leisti pakartotinai.
2. **Composite resource.** Projekto apžvalga.
3. **Error cases.** 400, 404, 409 ir 422 atsakymai.
4. **Authentication.** Registracija, prisijungimas, žetono atnaujinimas, pakartotinai
   panaudoto refresh žetono atmetimas, atsijungimas ir 401 atsakymai.
5. **Roles and deployment workflow.** 403 atsakymai kitoms rolėms ir svetimiems diegimams,
   diegimo patvirtinimas, atmetimas, atšaukimas ir užbaigimas, 409 netinkamai būsenai.

## 5. API

Visiems prieigos taškams, išskyrus registraciją, prisijungimą ir žetono atnaujinimą,
reikia `Authorization: Bearer <accessToken>` antraštės.

| Metodas | Kelias | Kas gali | Sėkmės atsakymas |
|---------|--------|----------|------------------|
| POST | `/api/auth/register` | visi | 201 |
| POST | `/api/auth/login` | visi | 200 |
| POST | `/api/auth/refresh` | visi | 200 |
| POST | `/api/auth/logout` | prisijungęs | 204 |
| GET | `/api/auth/me` | prisijungęs | 200 |
| GET | `/api/projects?search=&page=&pageSize=` | prisijungęs | 200 |
| GET | `/api/projects/{id}` | prisijungęs | 200 |
| POST | `/api/projects` | Admin | 201 |
| PUT | `/api/projects/{id}` | Admin | 200 |
| DELETE | `/api/projects/{id}` | Admin | 204 |
| GET | `/api/projects/{projectId}/environments?type=&requiresApproval=&page=&pageSize=` | prisijungęs | 200 |
| GET | `/api/projects/{projectId}/environments/{id}` | prisijungęs | 200 |
| POST | `/api/projects/{projectId}/environments` | Admin | 201 |
| PUT | `/api/projects/{projectId}/environments/{id}` | Admin | 200 |
| DELETE | `/api/projects/{projectId}/environments/{id}` | Admin | 204 |
| GET | `/api/projects/{projectId}/environments/{environmentId}/deployments?status=&from=&to=&page=&pageSize=` | prisijungęs | 200 |
| GET | `/api/projects/{projectId}/environments/{environmentId}/deployments/{id}` | prisijungęs | 200 |
| POST | `/api/projects/{projectId}/environments/{environmentId}/deployments` | prisijungęs | 201 |
| PUT | `/api/projects/{projectId}/environments/{environmentId}/deployments/{id}` | autorius iki įvykdymo, Admin | 200 |
| DELETE | `/api/projects/{projectId}/environments/{environmentId}/deployments/{id}` | autorius iki įvykdymo, Admin | 204 |
| POST | `/api/projects/{projectId}/environments/{environmentId}/deployments/{id}/approve` | ReleaseManager, Admin | 200 |
| POST | `/api/projects/{projectId}/environments/{environmentId}/deployments/{id}/reject` | ReleaseManager, Admin | 200 |
| POST | `/api/projects/{projectId}/environments/{environmentId}/deployments/{id}/cancel` | ReleaseManager, Admin | 200 |
| POST | `/api/projects/{projectId}/environments/{environmentId}/deployments/{id}/complete` | autorius, Admin | 200 |
| GET | `/api/projects/{id}/overview` | prisijungęs | 200 |
| GET | `/api/users` | Admin | 200 |
| PUT | `/api/users/{id}/role` | Admin | 200 |

Diegimo būseną nustato serveris. Naujas diegimas į apsaugotą aplinką gauna būseną
`PendingApproval`, į kitas aplinkas `Approved`. Toliau būsena keičiasi tik veiksmais:

| Veiksmas | Iš būsenos | Į būseną |
|----------|------------|----------|
| approve | PendingApproval | Approved |
| reject | PendingApproval | Rejected |
| cancel | PendingApproval, Approved | Cancelled |
| complete `{ "result": "Succeeded" \| "Failed" }` | Approved, InProgress | Succeeded, Failed |

Diegimo `_links` sąraše pateikiami tik tie veiksmai, kuriuos prisijungęs naudotojas gali
atlikti su tuo diegimu dabartinėje būsenoje.

Klaidos grąžinamos `application/problem+json` formatu (RFC 9457):

* **400**: užklausos nepavyksta perskaityti (sugadintas JSON, netinkamas reikšmės tipas,
  neteisingi užklausos parametrai);
* **401**: žetono nėra, jis netinkamas, pasibaigęs arba atšauktas atsijungus;
  neteisingas el. paštas ar slaptažodis;
* **403**: naudotojo rolė neleidžia atlikti veiksmo arba diegimas priklauso kitam naudotojui;
* **404**: resursas nerastas arba nepriklauso nurodytam tėviniam resursui;
* **409**: pavadinimas jau užimtas, trinamas resursas dar turi vaikinių įrašų, diegimo
  būsena neleidžia veiksmo arba administratorius bando keisti savo rolę;
* **422**: JSON perskaitytas, bet reikšmės pažeidžia validacijos taisykles.
