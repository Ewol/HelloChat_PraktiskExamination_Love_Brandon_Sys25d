# HelloChat

HelloChat är en konsolbaserad chattapp som ansluter till en färdig SocketIO server. Projektet skapades för den praktiska examinations uppgiften i kursen Introduktion till C#.
Jag har fått öva på nätverkskommunikation, realtidssystem, event-hantering samt generell C# programmering med inriktning att den ska vara OOP.
Appen fungerar helt i realtid, dvs att den tar emot meddelanden direkt, visar indikatorer på att någon skriver, har olika sorters rum man kan gå med i som är olika beroende på vad man vill chatta om och har stöd för direktmeddelanden.

## Funktioner
- Ansluter till en SocketIO server över Websocket
- Tidsstämplar och automatiskt färgval för olika användare
- Indikator på att någon skriver
- Visar när någon går med/lämnar appen/går till ett annat rum
- Man kan skicka vanliga meddelanden
- Man kan skicka direkta meddelanden till specifika användare och visas endast för den användaren
- Det finns 3 olika rum en användare kan gå med i: General, gaming och music. General sätts som automatiskt första rum
- Man kan visa chatt historik som sparas i en text fil och läses in vid appens start
- Man kan se vilka användare som är i rummet man är i
### Hjälpmeny / Kommandon
Har en hjälpmeny som visar vilka olika kommandon man kan göra samt vad de gör:
- /help = Visar hjälpmenyn
- /quit = Avslutar programmet
- /clear = Rensar konsollen
- /history "antal" = Visar X antal meddelande historik
- /dm "user" "text" = Skickar ett direktmeddelande till användare med text
- /join "rum" = Byter vilket rum man är i
- /rooms = Visar tillgängliga rum att gå med i
- /who = Visar vilka användare som är i rummet

## Användning
1. Starta programmet
2. Ange ditt användarnamn
3. Ansluter automatiskt till rummet General
4. Skriva vanliga meddelanden direkt
5. Använd kommandon för extra funktioner

## Protokoll
| Typ | Format |
| ------- | ------- |
| Meddelande | MSG |
| Gå med | JOIN |
| Lämna | LEAVE |
| Direktmeddelande | DM |
| Rumsbyte | SWITCH |
| Skrivindikator | TYPING |

Klienten presenterar dessa i realtid.

## Reflektioner
Jag tyckte att uppgiften var spännande och det var kul att få prova på att göra en chattapp och man förstår lite mer hur t.ex. Discord fungerar.
Jag valde att göra uppgiften själv då jag jobbar vid sidan av så det är svårt att matcha ihop när man kan arbeta på projektet tillsammans.
Det finns fortfarande lite småsaker som hade kunnat vara bättre i mitt projekt som att göra saker tydligare, att det inte blir lika klottrigt i konsollen,
samt att jag har hittat småbuggar som att när man ska skriva i konsollen hamnar det ibland på samma linje som det som användaren innan skrev och det skriver som över den texten.
Eller om man gjorde konsoll fönstret mindre så kunde saker hamna på olika linjer när man skrev in t.ex. användarnamn.
Utöver det är jag nöjd med resultatet och det hade definitivt kunna vara ett projekt att fortsätta arbeta med och utveckla. 
