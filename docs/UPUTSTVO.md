# Lotse – uputstvo za upotrebu

Lotse je tvoj lični, adaptivni trener za nemački do nivoa B2, za telc Deutsch B2 ili Goethe-Zertifikat B2 (svaki ispit u svom formatu). Aplikacija radi lokalno na tvom računaru, svi podaci ostaju kod tebe.

## 1. Instalacija i pokretanje

**Najlakše na Windowsu: jednom instaliraj, posle samo klikni.**

```powershell
powershell -ExecutionPolicy Bypass -File tools/install-windows.ps1
```

Skript napravi samostalnu kopiju u `%LOCALAPPDATA%\Lotse\app` i doda **Lotse** u Start meni i na desktop. Klik pokrene server u pozadini (ako već ne radi) i otvori pregledač. Nema terminala ni `dotnet run`.
- Podaci su u `%LOCALAPPDATA%\Lotse\data`, odvojeno od programa. Pri prvoj instalaciji skript tamo prekopira tvoju postojeću bazu iz `src/Lotse.Web/data`, sa ključem za sačuvani API ključ. Original ostaje netaknut.
- `-Autostart`: server se pokreće sam kad se prijaviš u Windows, pa je Lotse uvek spreman.
- Ažuriranje: posle `git pull` pokreni skript ponovo. Uklanjanje: `-Uninstall` (podaci ostaju).
- Log servera (i link za reset lozinke) je u `%LOCALAPPDATA%\Lotse\lotse.log`.
- Bez .NET SDK-a: svako izdanje na GitHubu ima zip. Raspakuj ga i dvaput klikni `Lotse starten.cmd`.

**Iz repozitorijuma (za razvoj):**

Potrebno: .NET 10 SDK (https://dotnet.microsoft.com/download). Za prepoznavanje govora Chrome ili Edge.

```bash
cd Lotse
dotnet run --project src/Lotse.Web
```

Otvori http://localhost:5178 (port piše u konzoli). Baza `src/Lotse.Web/data/lotse.db` nastaje pri prvom startu.

**Sa telefona (u istoj Wi-Fi mreži):**

```bash
dotnet run --project src/Lotse.Web --launch-profile lan
```

pa na telefonu otvori `http://<IP-adresa-računara>:5178` (IP vidiš sa `ipconfig`). Za govor i na telefonu koristi Chrome. U Chrome meniju „Zum Startbildschirm hinzufügen" – aplikacija se instalira kao PWA sa svojom ikonom, donjom navigacijom i bez adresne trake.

**Sa telefona bilo gde, besplatno i bez kartice (Tailscale):**

Instaliraj [Tailscale](https://tailscale.com/download) na računar i na telefon i prijavi se na oba istim nalogom (besplatan Personal plan). Onda:

```powershell
powershell -ExecutionPolicy Bypass -File tools/install-windows.ps1 -Autostart -Tailscale
```

Lotse dobije HTTPS adresu `https://<računar>.<tailnet>.ts.net` (vidiš je sa `tailscale serve status`) koju mogu da otvore samo tvoji uređaji. Ništa nije javno na internetu, ruter se ne dira. Uslov: računar je uključen. Zato `-Autostart`. Na telefonu otvori adresu u Chrome-u i instaliraj kao aplikaciju. Ukidanje: `tailscale serve reset`.

## 1a. Nalog

Prvi ekran koji vidiš je **Registrieren** – unesi email i lozinku (min. 8 karaktera), nema potvrde mejlom, odmah si ulogovan/a. Svaki sledeći nalog (npr. na drugom uređaju, ili neko drugi ko proba app) dobija potpuno svoj, prazan napredak – ništa se ne meša sa tvojim. Podaci ostaju samo na ovom računaru (lokalna SQLite baza), nikuda se ne šalju.

**Passkey umesto lozinke:** u Konto (klik na svoj email u meniju) → Passkeys → „Passkey hinzufügen“ – otisak prsta, lice ili PIN uređaja. Posle toga na login strani samo email + „Mit Passkey anmelden“. Radi na `localhost` ili preko HTTPS-a; sa telefona preko IP-adrese u lokalnoj mreži (http://192.168…) browser to ne dozvoljava – tu ostaje lozinka.

Zaboravljena lozinka: **Passwort vergessen?** na login strani. Kako na ovoj mašini nije podešen mejl-server, link za reset se ne šalje na mejl nego ispisuje u konzoli gde `dotnet run` radi – otvori terminal i potraži ga posle klika na „Link anfordern".

**Svetla ili tamna tema:** dugme sa mesecom/suncem gore desno menja temu i aplikacija to pamti (i posle reload-a, i na stranici za prijavu). U *Einstellungen → Design* biraš „Wie das Gerät“ (prati telefon/PC, i kad on uveče pređe na tamno), „Hell“ ili „Dunkel“. Izbor važi za taj browser.

„Alle Lerndaten löschen" (u Einstellungen) briše SAMO tvoj napredak (sesije, greške, savladanost tema) – ne i tvoj nalog, ne i tuđe naloge, ne Tutor-podešavanja (ključ ostaje) i ne zajedničku banku vežbi koje je Tutor generisao (nju dele svi nalozi na ovom računaru).

## 1b. Šta je novo u 0.8.0 (posle testa sa 10 persona)

- **Einstufung:** puna (28 zadataka, ~20 min) ili **kratka** (14, ~8 min). „Beenden“ pita: *Pausieren* (stanje ostaje, nastavljaš sa „Einstufung fortsetzen“ na Heute), *Abschließen* ili *Weiterüben*. Dnevne sesije možeš raditi i dok je Einstufung otvoren.
- **Pisanje bez API-ključa:** posle „Abgeben und selbst prüfen“ app sama pronalazi tipične greške (haben/sein u Perfektu, glagol na kraju posle *weil/dass*, zarez, ä/ö/ü/ß, padež posle predloga, n-deklinacija, član, glagol + predlog, registar, „Mit freundlichen Grüßen“, dužina, veznici) i upisuje ih u Fehlerjournal. Šta pravila ne vide (sadržaj, struktura, izbor reči) – ostaje Selbstcheck.
- **Nacrt je siguran:** tekst se čuva u browseru dok pišeš; posle reload-a se vraća. Predat tekst čeka Selbstcheck i posle reload-a.
- **Themen:** legenda boja sada filtrira po oblasti (klik = filter, drugi klik = sve).
- **Ponavljanja po FSRS-u:** intervali prate krivu zaborava (stavka dolazi kad verovatnoća sećanja padne na 90 %); ništa ne moraš da menjaš.
- **Tastatura:** vidljiv fokus, „Zum Inhalt springen“ na prvi Tab, posle „Prüfen“ fokus je na „Weiter“ (Enter nastavlja).
- **Fond reči:** 11 novih tematskih paketa (Arbeit, Gesundheit/Pflege, Umwelt, Medien, Bildung, Geld, Wohnen/Mobilität, Charakter/Gefühle, Präfixverben, IT-Beruf, C1-gehoben).

## 1c. Prirodan nemački glas (preporučeno, jednom po računaru)

Bez ovog koraka app čita nemački glasovima koje nudi sam pregledač. Na Windowsu su to stare Hedda/Katja/Stefan i zvuče osetno robotski. Jedna komanda to menja:

```powershell
powershell -ExecutionPolicy Bypass -File tools/install-piper.ps1
```

Skript preuzima **Piper** (MIT, ~21 MB) i dva nemačka glasa u `%LOCALAPPDATA%\Lotse` (~120 MB ukupno):

| Glas | Uloga |
|---|---|
| `de_DE-thorsten-medium` | podrazumevani i muški — Herr Krüger, Jonas, Tarek, tvoje replike |
| `de_DE-kerstin-low` | ženski — Sabine, Lena, Ana, Frau Kaya, Prüferin |

Sve radi **offline**: nema ključa, nema interneta, nijedna rečenica ne napušta računar. Rečenica se izgovori za oko pola sekunde i posle toga je keširana, pa je ponovno slušanje trenutno.

Ništa ne moraš da podešavaš — app sama pronađe glasove i pri startu u konzoli ispiše `Lokale Sprachausgabe aktiv: ...`. Ako preskočiš ovaj korak, sve i dalje radi, samo sa starim glasovima pregledača. Skript smeš da pokreneš više puta; preskače ono što već postoji.

> Glasovi **nisu** deo repozitorijuma (preveliki su), pa ovaj korak ponavljaš na svakom novom računaru posle `git clone`.

## 1d. Zielniveau: B2 ili C1

U **Einstellungen**, pored termina ispita, biraš cilj:

- **B2 – Prüfungsvorbereitung** (podrazumevano): težišta ostaju na B2.2 i ispod. Najkraći put do ispita.
- **C1 – darüber hinaus**: težišta smeju da idu do C1, pa u dnevne sesije ulaze i tri C1-teme i B2.2-gramatika. C1-tema ima tri:
  - `Gehobener Wortschatz & Nominalstil` — biran rečnik (erörtern, gewährleisten, maßgeblich);
  - `Gehobene Satzverknüpfung` — zumal, sofern, wohingegen, ungeachtet, geschweige denn, „so … auch“. Zamka tu nikad nije značenje nego **položaj glagola**: veznik ga šalje na kraj, prilog ga ostavlja na drugom mestu, a genitivni predlog traži genitiv;
  - `Feste Wendungen & Funktionsverbgefüge` — sklopovi koji se ne mogu sastaviti reč po reč (*Rechnung tragen*, *ins Gewicht fallen*, *den Ausschlag geben*).

Šta se **ne** menja: Einstufung (ona ionako meri granicu B1/B2), težina zadataka u odnosu na tvoj izmereni nivo, i strana **Goethe B2** (ranije „Prüfung B2“) — ona ostaje ispit po Goethe-B2 obrascu i to ti izričito piše kad je cilj C1. Ova app nema C1-ispit i ne pretvara se da ga ima.

Kad je cilj C1, na strani Heute uz „B2-Bereitschaft" stoji i druga linija **C1-Nähe** — koliko ti sedi gradivo iznad B2. To nije druga „spremnost za ispit", nego mera savladanosti; dok ima malo podataka piše „(Schätzung)".

## 1e. Branche (oblast u kojoj radiš)

U **Einstellungen** pored polja „Beruf" (slobodan tekst, koji ide tutoru kao kontekst) sada biraš i **Branche**: IT/Software, Pflege, Bau/Handwerk, Medizin, Büro/Verwaltung, Handel/Verkauf, Elektrotechnik/Energie — ili ništa.

Dve branše imaju i sopstveni fond reči:

- **Pflege** — 50 zadataka iz ugla negovatelja, ne pacijenta: `Pflegedokumentation`, `Pflegegrad`, `Schichtübergabe`, razlika `Grundpflege` ↔ `Behandlungspflege`, `Sturzprophylaxe`, plus glagoli kojima se piše izveštaj (*verabreichen*, *abzeichnen*, *anordnen*).
- **Elektrotechnik** — 59 zadataka na sopstvenoj temi `Elektrotechnik, Anlagen & Instandhaltung`: od `Spannung`, `Stromkreis` i `Schaltplan` do `Inbetriebnahme`, `Abnahmeprüfung`, `Störungsmeldung` i `Prüfbericht`. Ova branša diže i temu `IT & Software`, jer isti čovek u istoj smeni čita i šemu i SPS kod.

Efekat je namerno mali i objašnjiv:

- par rečničkih tema dobije blagu prednost (Pflege/Medizin → `Gesundheit & Körper`, Elektrotechnik → `Elektrotechnik …` i `IT & Software`, Bau → `Wohnen & Mobilität` i `Arbeit & Karriere`, IT → `IT & Software` …),
- kad su dva zadatka podjednako prikladna, pobeđuje onaj iz tvoje oblasti,
- kad je to odlučilo, u obrazloženju zadatka piše zašto: *„Vorgezogen, weil du in der Pflege arbeitest."*

Šta se **ne** dešava: tvoje slabosti i dalje odlučuju šta se vežba. Ako ti je pasiv slab, dobijaš pasiv — bez obzira na branšu. Branša nikad ne sakriva gradivo i ne pravi ti „ugodnu zonu".

> **Priča u kursu ostaje ista.** 24 lekcije prate posao u softverskoj firmi — to je autorova priča i namerno je IT-obojena. Branša utiče na *vežbe i rečnik*, ne na lekcije.

Bez izbora sve radi tačno kao i pre.

## 1f. Tvoje ime u kursu

U **Einstellungen** unosiš **Vorname** i **Nachname**. Kurs onda oslovljava tebe: mejl od Herr Krügera glasi „Sehr geehrter Herr *tvoje prezime*", a potpisi u uzornim rešenjima nose tvoje ime.

Ako polja ostaviš prazna, kurs koristi zamensko ime (npr. „Herr Keller"). Spisak namerno ne sadrži nijedno prezime likova iz priče i vežbi — inače bi ti šefica Sabine Berger mogla ispasti rođaka. Ono se bira iz malog spiska po tvom nalogu, pa je uvek isto za tebe — priča ostaje dosledna — a dva naloga na istom računaru retko dobiju isto ime.

Tehnički: u sadržaju stoje `{Vorname}`, `{Nachname}` i `{Name}`, a ime se ubacuje tek kad se lekcija ili zadatak predaju **tebi**. Zajednička baza zadataka ostaje neutralna, pa se imena ne mešaju između naloga na istom računaru.

## 1g. Nedeljni cilj i tri broja o pamćenju

U **Einstellungen** biraš **Wochenziel** (30–300 minuta nedeljno, podrazumevano 60). Na strani **Heute** stoji traka: „48 von 60 Minuten diese Woche". Nedelja počinje ponedeljkom, broje se samo završene sesije.

**Ponedeljkom** iznad toga dobiješ dvoredni **Wochenrückblick** o prethodnoj nedelji: koliko zadataka, koliki procenat tačno, koliko reči „sedi" i koja ti je tema bila najteža. Bez tutora i bez interneta — sve se računa iz tvojih tabela.

Na strani **Fortschritt** su tri kartice iz FSRS-stanja:

| Kartica | Šta znači |
|---|---|
| **Wörter, die sitzen** | stavke čija stabilnost pamćenja prelazi 21 dan |
| **Fällig in den nächsten 7 Tagen** | koliko ponavljanja stiže po danima; sve zaostalo se broji na „danas" da se ne sakrije |
| **Behalten** | koliki deo zakazanog gradiva bi upravo sada pogodio iz prve |

Nema poena, bedževa ni rang-liste — ovo je alat za jednog čoveka, pa nema koga da prestigneš (obrazloženje u `docs/KONZEPT.md` §5).

> Sitnica radi poštenja: piše „davon diese Woche wiederholt", a ne „novo ove nedelje". Istorija starih stabilnosti se ne čuva, pa se ne može znati kada je tačno neka stavka prešla granicu od 21 dana — a izmišljen precizan broj je gori od dosadnog tačnog.

## 1h. Kuda ide „B2-Bereitschaft"

Pored procenta spremnosti na strani **Heute** stoji i strelica: **▲ 3 % seit letzter Woche**, ▼ ako je palo, ili „unverändert".

App svaki dan kad otvoriš Heute zapiše jedno očitavanje i poredi ga sa onim od pre otprilike nedelju dana (6–8 dana). Dok takvog zapisa nema, linija se **ne prikazuje** — bolje ništa nego izmišljen trend.

## 1i. Imena tema na razumljivom jeziku

Na strani **Heute** teme se sada zovu onako kako se objašnjavaju, a ne kako se zovu u gramatici: umesto „Hauptsatz: Verb an Position 2 & TeKaMoLo" piše **„Satzbau: das Verb steht an zweiter Stelle"**.

Na stranicama **Themen** i **Fortschritt** ostaje stručni naziv — tamo tražiš temu, a ne dobijaš zadatak.

## 1j. Sitnice koje se primete

- Dugmad za start sesije se sada zaključaju i vrte spinner dok se sesija priprema (ranije je izgledalo kao da klik nije registrovan).
- U **Einstufung**: ako promašiš laku zadatak neke teme, teži zadatak iste teme se preskače uz oznaku *„übersprungen – Grundlage fehlt"*. Nema smisla pitati teže kad lakše ne ide.
- Na **Fortschritt** teme koje već sede sklapaju se u grupu **„Sitzt (n)"**, pa strana pokazuje ono što još treba raditi.

## 1k. Jezik objašnjenja: srpski ili engleski

U *Einstellungen → Erklärsprache* biraš na kom jeziku ti app objašnjava nemački. **Sama aplikacija ostaje na nemačkom** — meni, zadaci, povratne informacije, sve. To je i poenta: živiš u ciljnom jeziku.

Menja se samo most:

| Gde | Srpski | Engleski |
|---|---|---|
| Vokabular (924 reči) | „propratno pismo" | „cover letter" |
| Prevodi (75 rečenica) | „Imam sastanak u tri sata." | „I have an appointment at three o'clock." |
| Druga kolona u gramatičkoj tabeli | srpski ekvivalent | engleski ekvivalent |
| Kontrastivne napomene | poređenje sa srpskim | poređenje sa engleskim |

Bitno: engleske napomene **nisu prevod** srpskih. „sa + instrumental → mit + Dativ" Englezu ne znači ništa, pa tamo piše da engleski predlozi uopšte nemaju padež. Isto pravilo, drugi polaznik. Zato se ponegde napomene i suprotstavljaju: kod „so schnell wie / schneller als" srpskom polazniku se kaže da je to česta greška (srpski koristi „kao" za oba), a engleskom da mu maternji jezik tu izuzetno pomaže („as fast as" / „faster than").

Promena važi odmah, bez restarta, i vezana je za tvoj nalog — drugi nalog na istom računaru može imati drugi jezik.

## 2. Prvi dan: Einstufung

Na početnoj strani klikni **Einstufung starten**: 28 kratkih zadataka iz 14 ključnih tema, oko 15–20 minuta, prvo lakši prolaz kroz sve teme, pa teži. Odgovaraj iskreno, „Weiß ich nicht" je legitiman odgovor – cilj je da sistem zna gde stojiš, ne da skupiš poene. Ako prekineš pre 70 %, ne računa se; nastavi kasnije preko **Weitermachen**.

## 2a. Zvanični telc Übungstest: najbolji test za prognozu

telc → **Übungstests** (`/telc/material`) skuplja ono što objavljuju telc, Goethe-Institut i Deutsche Welle, plus Klettovo Testbuch. Svaki link je proveren na stranici izdavača:
- **telc Deutsch B2 Übungstest 1**: cela pismena i usmena provera, ključ rešenja, kriterijumi ocenjivanja i audio (ZIP sa telc.net, ili PDF i MP3 iz telc prodavnice, oba besplatno). Format i bodovi u Lotse-u su uzeti baš iz ovog testa.
- **Übungstest Version 2 i 3**: isto, ali u štampi i plaćeno (12,50 € po svesci).
- **telc B1 Übungstest 1**: za zagrevanje, ne ulazi u B2 prognozu.
- **Klett, „Mit Erfolg zu telc Deutsch B2 – Testbuch“** (plaća se): četiri modeltesta u telc formatu, u starijem izdanju tri. Svaki se upisuje posebno (Modelltest 1–4) i ulazi u prognozu kao simulacija. Format i bodovi su isti, ali ih nije napravio telc, pa je telc Übungstest 1 i dalje najtačnija mera.
- **Handbuch** (ciljevi i teme) i **Tipps zur Prüfungsvorbereitung** (ocenjeni primeri mejlova sa komentarom ocenjivača).
- **Goethe B2 Übungsmaterial** kao dodatni Lesen/Hören, i **DW Langsam gesprochene Nachrichten** (B2, svaki dan, sa tekstom), što je tačno format Hörverstehen Teil 1.

Preporuka: Übungstest 1 uradi odmah, na papiru, pod ispitnim uslovima (90 minuta u komadu, pa 20 minuta Hören). Na istoj stranici upiši broj tačnih odgovora po delu, a Lotse ga preračuna u telc bodove. Rezultat se računa kao simulacija u prognozi. Version 2 sačuvaj za otprilike tri nedelje pre ispita. Upisani rezultati ne menjaju procenu tvojih gramatičkih tema, jer broj bodova na papiru ne kaže koje je pravilo palo.

Lotse ne kopira te testove u aplikaciju: zaštićeni su i ostaju kod izdavača. Sopstveni zadaci u Lotse-u su napisani u istom formatu.

## 2b. Kurs: 24 lekcije sa pričom (dva dela)

Pored dnevnih sesija postoji **Kurs** (meni → Kurs): 24 lekcije u dva dela koje prate tvoje dve godine u firmi Nordlicht GmbH u Bremenu.

- **Teil 1 (L01–L12, B1+ → B2):** prvi dan u timu, prvi mejl šefici, stand-up, ljut klijent, Bürgeramt, stan i komšije, lekar, pad produkcionog sistema, debata o radu od kuće, vikend, razgovor o plati, dan ispita.
- **Teil 2 (L13–L24, B2):** uvodiš novog kolegu Tareka (članovi i rod), roditeljski sastanak u vrtiću (zavisne rečenice), organizuješ Betriebsausflug (glagoli s predlozima), prezentuješ klijentu (deklinacija prideva), rešavaš sukob s Lenom (povratni glagoli, negacija), večernji kurs na VHS (lažni prijatelji, tvorba reči), osporavaš Nebenkostenabrechnung (genitiv), glasine o fuziji (subjektivni modalni glagoli), interna prijava za vođu tima (participi kao pridevi), slušanje vesti (indirektni govor), pa dva ispitna dana: Lesen i Schreiben – i položen B2.

Svaka lekcija ima:
- **Situaciju kao dijalog** u kom biraš svoje replike; svaka od tri opcije dobija objašnjenje zašto je (ne)prikladna. Tu je srž lekcije. Dugme „Gespräch anhören" čita ceo dijalog – muški i ženski likovi različitim glasom, ako si uradio korak 1c. **Ime govornika se ne izgovara**: ko govori već vidiš pored replike, a svaki lik ima svoj glas, pa bi „Sabine:" pred svakom rečenicom samo prekidalo nemački zbog kojeg slušaš.
- **Objašnjenje gramatike** sa tabelom nemački ↔ srpski i zvučnikom uz svaki primer.
- **10–11 interaktivnih koraka**: razgovor, „Fehler finden" (klikni pogrešnu reč u kolegin mejl), spajanje parova, praznine, prevodi.
- **Završni zadatak**: pišeš ili govoriš sam.
- **Merksatz** – jedna rečenica koju nosiš sa sobom.

Redosled prati težinu; početna strana uvek predlaže sledeću lekciju. Lekcije možeš ponavljati, napredak i ocena se pamte.

## 3. Svaki dan: jedno dugme

Na strani **Heute** Lotse već zna šta ti treba i predlaže sesiju (npr. „Schwerpunkt Passiv · 2 Wiederholungen · eine Sprechaufgabe"). Klikni **10 Minuten starten** (ili 5/15/30). Redosled u sesiji je namerno takav:

1. **Wiedervorlage** – teme koje su bile slabe i „oporavile se" proverava ponovo posle 7, 21 i 60 dana.
2. **Wiederholung** – zadaci koji su po rasporedu ponavljanja dospeli.
3. **Schreiben / Sprechen** – jedan produktivni zadatak, naizmenično.
4. **Schwerpunkt** – vežbe na trenutno najslabijim temama, malo iznad tvog nivoa.
5. **Lesen / Hören** – kad ima vremena.

Svaki zadatak nosi razlog zašto je izabran. Tastatura: **Enter** proverava i ide dalje, cifre **1–4** biraju odgovor kod višestrukog izbora.

Kako se ocenjuje: velika/mala slova, ä→ae, ß→ss, jedna slovna greška u dugoj reči i vokabular bez člana računaju se kao „fast richtig" – ali svaki takav propust se beleži, jer baš to ispitivači gledaju.

## 4. Pisanje i govor

- **Schreiben**: kratki zadaci (5 min) za posao i svakodnevicu, plus ispitni formati Teil 1 (forum, 150 reči) i Teil 2 (formalna poruka, 100 reči). Bez API ključa: predaš tekst i sam se oceniš po rubrici uz uzorno rešenje. Sa ključem: Claude ocenjuje po ispitnim kriterijumima, označava greške kodom i prepisuje tvoje rečenice na B2.
- **Sprechen**: klikni mikrofon, govori, transkript se pojavljuje i možeš ga ispraviti pre slanja. Vortrag (Teil 1) ima standardne četiri tačke; Diskussion (Teil 2) sa ključem ima KI-partnera koji zastupa suprotnu poziciju.
- **Sprechen → Aussprache**: čitaš naglas rečenice koje se koriste na usmenom delu ispita (mišljenje, diskusija, izlaganje, sastanak). Browser zapisuje šta je čuo, a svaka reč dobije oznaku: zelena linija znači razumeo, talasasta narandžasta znači čuo nešto drugo, a tačkasta crvena znači nije čuo. Klikom na reč čuješ kako se izgovara. Ovo meri koliko te razume program za prepoznavanje govora, a ne tačnu fonetiku. Ipak dobro pokazuje koju reč treba da ponoviš. Radi u Chrome-u i Edge-u.
- **Goethe B2** (ranije „Prüfung B2“): format Goethe ispita sa savetima po delovima, prognoza po modulima i simulacije.
- **telc B2**: pri prvim koracima na Heute biraš ispit (telc ili Goethe) i datum. Sa telc izborom Heute pokazuje telc prognozu u bodovima, a Goethe moduli ostaju sklopljeni ispod. **Simulacija** ide kao na ispitu: Leseverstehen i Sprachbausteine su jedan blok od 90 minuta sa jednim satom; između pet delova se slobodno prelazi, predaje se sve odjednom, a posle vidiš koliko je vremena otišlo na koji deo. Zatim bez pauze Hören, pa Schreiben (30 min). Pre usmenog dela ima 20 minuta pripreme: tekst za Teil 2, situacija za Teil 3 i polje za beleške, koje vidiš i tokom usmenog dela. Za **Mündlich Teil 1** su istaknute sedam ispitnih tema (knjiga, film, putovanje, muzički događaj, sportski događaj, važna osoba, važno iskustvo); njih spremi kod kuće. Prognoza ti kaže i kad se neki deo oslanja samo na kratke vežbovne tekstove, jer je tada verovatno previsoka.

## 5. Praćenje

- **Fortschritt**: savladanost po temi (bledo = malo podataka), aktivnost 30 dana, oznaka za zakazane Wiedervorlage.
- **Fehlerjournal**: svaka greška sa kodom, iz vežbi i iz ocena tutora. Ono što se gomila ide u sledeće sesije.
- **Themen**: kad hoćeš baš određenu temu (pre sastanka, na primer) – **Fokus-Session**. Sa ključem: **Auffüllen** puni banku za 3 najslabije teme; kod tema čitanja/slušanja generiše nove tekstove u ispitnom formatu.

## 6. KI-tutor (opciono): Claude ili bilo koji drugi model

Tutor ocenjuje pisanje i govor, igra partnera u diskusiji i generiše zadatke.

**Najlakše: u samoj aplikaciji.** *Einstellungen → KI-Tutor*: izaberi provajdera iz liste (Groq je preporučen: besplatan i brz), nalepi ključ, klikni **Verbindung testen** (vidiš latenciju i odgovor), pa **Speichern & aktivieren**. Ključ se čuva šifrovano na tvom računaru (ASP.NET Data Protection) i ne ide nigde osim ka provajderu. Promena važi odmah, bez restarta. Ako nešto ne štima, poruka ti kaže tačno šta (npr. „Schlüssel abgelehnt (401)", „Modell nicht gefunden – ollama pull").

Groq ključ: https://console.groq.com/keys (besplatan nalog, model `openai/gpt-oss-120b` — 30 zahteva u minutu, 1.000 dnevno; stari Llama modeli su od avgusta 2026 samo za enterprise naloge).

Ispod su alternative preko okruženja/konfiguracije, za one koji to više vole.

**A) Claude (najbolji kvalitet, plaća se po potrošnji, oko 4 centa po oceni teksta sa Opus, petina sa Sonnet):**

```bash
setx ANTHROPIC_API_KEY "sk-ant-..."
```

ili `dotnet user-secrets set "Lotse:Tutor:ApiKey" "sk-ant-..."` u folderu `src/Lotse.Web`. Model u `appsettings.json` → `Lotse:Tutor:Model` (`claude-opus-5` ili jeftiniji `claude-sonnet-5`).

**B) Bilo koji OpenAI-kompatibilni model.** Provajder `OpenAi` radi sa svakim serverom koji govori `chat/completions`:

| Gde | BaseUrl | Ključ | Napomena |
|---|---|---|---|
| Ollama (lokalno, besplatno) | `http://localhost:11434/v1` | ne treba | `ollama pull qwen2.5:7b`; **obavezno podigni `num_ctx`, vidi dole**; na CPU sporo (minuti po oceni), sa GPU brzo |
| LM Studio (lokalno) | `http://localhost:1234/v1` | ne treba | učitaj model u LM Studio, uključi server |
| Groq (cloud, besplatna kvota, vrlo brzo) | `https://api.groq.com/openai/v1` | `GROQ_API_KEY` | `openai/gpt-oss-120b` (30/min, 1.000/dan); stari Llama modeli su od 16.08.2026 samo enterprise |
| OpenRouter (cloud, jedan ključ za stotine modela) | `https://openrouter.ai/api/v1` | `OPENROUTER_API_KEY` | `meta-llama/llama-3.3-70b-instruct` — pay-per-use, delić centa po oceni; `:free` varijante više ne postoje |
| Mistral / DeepSeek / OpenAI | njihov `/v1` URL | `MISTRAL_API_KEY` / `DEEPSEEK_API_KEY` / `OPENAI_API_KEY` | `mistral-medium-3504`, `deepseek-v4-flash`, `gpt-5.6-terra` (stanje 08.09.2026) |

### Ollama: podrazumevani kontekst je premali (najskuplja zamka)

Ollama podrazumevano daje modelu prozor od 4096 tokena. Za **test veze** to je dovoljno i sve izgleda zeleno — ali cela ocena teksta je oko 790 ulaznih plus 800 izlaznih tokena i pri tom podešavanju **nikad se ne završi**. Izmereno na ovom računaru (qwen2.5:7b, GPU):

| Podešavanje | Trajanje | Ishod |
|---|---|---|
| `num_ctx` 4096 (podrazumevano) | 600 s | ništa |
| `num_ctx` 8192 | **117 s** | ispravan JSON |

JSON-šema nije kriva (122 s sa njom, 139 s bez) — kontekst jeste. Napravi izvedeni model jednom; to je samo sloj podešavanja nad istim fajlovima i ne troši dodatni disk:

```bash
printf 'FROM qwen2.5:7b\nPARAMETER num_ctx 8192\n' > Modelfile
ollama create qwen2.5-lotse -f Modelfile
```

Zatim u *Einstellungen → KI-Tutor* upiši `qwen2.5-lotse` kao model.

### Zeitlimit je Antwort

Ispod modela stoji i **Zeitlimit je Antwort (Sekunden)**. Lokalni provajderi kreću od **300 s**, cloud od 120 s, jer 7B model na desktop GPU-u traži jedan do tri minuta za punu ocenu. Ako ti se javi „Zeitüberschreitung" posle dva minuta čekanja, to je ovaj broj — podigni ga, ne menjaj model.

Primer pokretanja sa Ollamom:

```bash
ollama pull qwen2.5:7b
dotnet run --project src/Lotse.Web -- --Lotse:Tutor:Provider=OpenAi --Lotse:Tutor:BaseUrl=http://localhost:11434/v1 --Lotse:Tutor:Model=qwen2.5:7b
```

Trajno: iste vrednosti u `src/Lotse.Web/appsettings.Local.json` (fajl je u `.gitignore`), primer je `appsettings.Ollama.json`. Ključ za cloud provajdere: `setx OPENAI_API_KEY "..."`.

Iskreno o kvalitetu: modeli od 3B parametara greše u nemačkoj gramatici i ponekad izmišljaju kodove grešaka (nepoznati kodovi se odbacuju, ne kvare tvoj model). Izmereno na ovom računaru bez GPU-a: `llama3.2` (3B) daje ocenu za 8–9 minuta i ocenio je tekst sa očiglednim greškama sa 100 % – tehnički radi, pedagoški ne vredi. Od 7B (qwen2.5, gemma3, mistral) ocena je upotrebljiva; 70B preko Groq/OpenRouter je blizu Claude Sonnet-u. Za ispitnu pripremu Claude ostaje merilo.

## 7. Podešavanja i reset

**Einstellungen**: ime (za uzorna rešenja), zanimanje (kontekst za tutora), dnevni minuti, datum ispita (početna strana onda odbrojava). „Alle Lerndaten löschen" briše samo tvoj napredak, sadržaj ostaje.

**Deine Daten → „Lernstand herunterladen (JSON)"** preuzima ceo tvoj lernstand kao jednu datoteku: profil, stanje po temama, plan ponavljanja, sesije, odgovore, tekstove, dnevnik grešaka i telc rezultate. Korisno kao rezervna kopija pre reseta ili pre prelaska na drugi računar. Lozinka, passkey-evi i API ključ nisu u njoj.

## 8. Uz Claude Chat

**Najbolje preko MCP-a** ([MCP.md](MCP.md)). Kad povežeš Claude Desktop ili Claude Code sa Lotse-om, chat sam vidi tvoj datum ispita, najslabije teme i dnevnik grešaka. Ne moraš ništa da kopiraš. Na kraju razgovora upiše greške u Lotse i doda vežbe za tvoje slabe teme, a sledeća sesija u aplikaciji onda cilja baš njih. Bodove i ponavljanja ne može da menja: vežba se i dalje u aplikaciji. Kratko uputstvo:

1. Pokreni Lotse bar jednom.
2. Pokreni `dotnet build tools/Lotse.Mcp`.
3. U Claude Desktop → Settings → Developer → Edit Config dodaj `lotse` server sa `--user tvoj@email` (primer je u MCP.md).
4. U chatu izaberi prompt **„Mit Lotse üben“**.

Bez MCP-a: u Claude Projektu koristi prompt iz `docs/CLAUDE_CHAT_PROMPT.md`. Greške koje tamo dobiješ vežbaj ovde kao Fokus-Session, a „häufigste Fehler“ odavde zalepi u chat.

## 9. Ako nešto ne radi

- Prvo: *Einstellungen → Zustand der App → Prüfen*. Vidiš stanje sadržaja, baze i tutora; **Reparieren** sam sređuje šta može (tabele, integritet, zaostale sesije, neispravne generisane zadatke) i kaže šta je uradio. Isto maštinski: http://localhost:5178/health.
- Ako se stranica „sruši", aplikacija pokazuje prijateljsku poruku sa dugmetom „Noch einmal" – tvoj napredak je već sačuvan.
- Aplikacija se ne pokreće: proveri `dotnet --version` (treba 10.x) i da port 5178 nije zauzet (`--urls http://localhost:5311`).
- Mikrofon ne radi: samo Chrome/Edge; dozvoli mikrofon u pregledaču; možeš i da kucaš transkript.
- Zvuk robotski: nisi pokrenuo `tools/install-piper.ps1` (vidi 1c). U konzoli piše koji je glas aktivan – `Lokale Sprachausgabe aktiv: ...` znači da Piper radi, `nicht eingerichtet` znači da app koristi glasove pregledača.
- Nema zvuka uopšte: bez Pipera trebaju ti glasovi pregledača – Windows: Einstellungen → Zeit und Sprache → Sprache → Deutsch dodati. Sa Piperom to nije potrebno.
- Svi likovi zvuče isto: nedostaje ženski glas `de_DE-kerstin-low`; pokreni skript iz 1c ponovo.
- Log servera vidiš u konzoli u kojoj si pokrenuo `dotnet run`, a kod instalacije preko `install-windows.ps1` u `%LOCALAPPDATA%\Lotse\lotse.log`.
