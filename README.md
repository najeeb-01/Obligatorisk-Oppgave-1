# README – Obligatorisk Oppgave 1

## IS-110 Objektorientert programmering

## Beskrivelse

Dette prosjektet er en C# Console applikasjon som simulerer et enkelt universitetssystem.
Programmet håndterer brukere, kurs og et bibliotek med utlån og historikk.
Løsningen er laget med fokus på objektorientert design og grunnleggende C#-konsepter.

## Funksjonalitet

### Brukere

* Registrere studenter
* Registrere utvekslingsstudenter med ekstra informasjon
* Registrere ansatte
* Felles baseklasse for alle brukere

### Kurs

* Opprette kurs med kode, navn, studiepoeng og maks plasser
* Melde student på kurs med kapasitetssjekk
* Melde student av kurs
* Vise kurs og deltakere
* Søke etter kurs basert på kode eller navn

### Bibliotek

* Registrere bøker med id, tittel, forfatter, år og antall
* Låne bok til student eller ansatt
* Hindre utlån hvis ingen eksemplarer er tilgjengelig
* Returnere bok
* Vise aktive lån
* Vise historikk over lån

## Tekniske konsepter

Programmet bruker følgende konsepter fra objektorientert programmering:

* Arv: Student og Ansatt arver fra Bruker
* Polymorfisme: Lån kobles til Bruker, som kan være både Student og Ansatt
* Innkapsling: Egenskaper med get og set
* Konstruktører: Brukes til å initialisere objekter
* Kolleksjoner: List brukes til å lagre data i minnet
* Kontrollstrukturer: løkker og betingelser

## Hvordan kjøre programmet

1. Åpne prosjektet i Visual Studio
2. Bygg løsningen
3. Kjør programmet
4. Bruk menyen i konsollen for å teste funksjonalitet

## Eksempel på bruk

* Opprett en student
* Opprett et kurs
* Meld studenten på kurset
* Registrer en bok
* Lån boken til studenten
* Returner boken og se historikk

## Begrensninger

* Data lagres kun i minnet og forsvinner når programmet avsluttes
* Ingen database er brukt
* Enkel input-validering

## Student: 
* Najeebullah Maroof
