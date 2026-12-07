# AquaConnect - .NET Project

**Nederlands | [English](#english)**

## Nederlands

### Over het project

AquaConnect is een webapplicatie die wordt ontwikkeld als groepsproject binnen de opleiding Graduaat Programmeren aan Thomas More in Geel.

De applicatie is bedoeld om het beheer van een zwemclub te ondersteunen, waaronder zwemmers, trainers, wedstrijden en inschrijvingen.

Het project is momenteel nog in ontwikkeling.

### Mijn bijdrage

Binnen dit groepsproject heb ik gewerkt aan twee functionaliteiten: wedstrijdreeksen beheren en groepsleden beheren.

#### Wedstrijdreeksen beheren

Deze functionaliteit stelt de voorzitter in staat om wedstrijdreeksen binnen bestaande wedstrijden te beheren.

- Overzicht van alle wedstrijdreeksen bekijken.
- Wedstrijdreeksen filteren op wedstrijd.
- Nieuwe wedstrijdreeksen toevoegen nadat een wedstrijd is geselecteerd.
- Bestaande wedstrijdreeksen wijzigen.
- Wedstrijdreeksen verwijderen via soft delete.
- Verplichte formuliervelden valideren.
- Het huidige en maximale aantal inschrijvingen weergeven.
- Wijzigingen van reekstype en geslacht blokkeren wanneer er actieve inschrijvingen zijn.
- Verwijderen van wedstrijdreeksen met actieve inschrijvingen blokkeren.
- Duidelijke succes- en foutmeldingen weergeven.

Mijn bijdrage richt zich op het beheer van wedstrijdreeksen, niet op het aanmaken of beheren van de wedstrijden zelf.

#### Groepsleden beheren

Deze functionaliteit stelt trainers in staat om de zwemmers binnen hun eigen trainingsgroep te beheren.

- Overzicht van eigen groepsleden en beschikbare zwemmers bekijken.
- Persoonlijke gegevens van zwemmers bekijken.
- Trainerhistoriek weergeven.
- Zwemmers toevoegen aan een trainingsgroep.
- Zwemmers verwijderen uit een trainingsgroep.
- Zwemmers inactief zetten.
- Historiek van relaties tussen trainers en zwemmers bijhouden.
- Bevestigingspagina's weergeven.
- Duidelijke succes- en foutmeldingen weergeven.

### Informatie over deze repository

Deze repository is bedoeld als onderdeel van mijn persoonlijke portfolio en richt zich op mijn eigen bijdragen aan AquaConnect.

Een aantal gedeelde modellen en architectuurcomponenten komt uit de bestaande projectstructuur. Deze zijn toegevoegd om context te geven aan mijn implementatie.

Omdat dit een selectie uit een groter groepsproject is, bevat deze repository niet de volledige applicatie en kan deze niet zelfstandig worden uitgevoerd.

### Projectstatus

Momenteel in ontwikkeling.

---

## English

### About the project

AquaConnect is a web application developed as part of a team project during my Associate Degree in Programming at Thomas More in Geel, Belgium.

The application is designed to support the management of a swimming club, including swimmers, trainers, competitions and registrations.

The project is currently under development.

### My contributions

Within this team project, I worked on two main functionalities: competition series management and training group management.

#### Competition Series Management

This functionality allows the club chairman to manage swimming series within existing competitions.

- Display an overview of all competition series.
- Filter competition series by competition.
- Add new competition series after selecting a competition.
- Edit existing competition series.
- Delete competition series using soft delete.
- Validate required form fields.
- Display current registrations and maximum capacity.
- Prevent changes to the series type and gender when active registrations exist.
- Prevent deletion of competition series with active registrations.
- Display clear success and error messages.

My contribution focuses on managing competition series, not on creating or managing the competitions themselves.

#### Training Group Management

This functionality allows trainers to manage swimmers within their own training groups.

- Display current group members and available swimmers.
- View personal details of swimmers.
- Display trainer history.
- Add swimmers to a training group.
- Remove swimmers from a training group.
- Set swimmers to inactive.
- Maintain historical relationships between trainers and swimmers.
- Display confirmation pages.
- Display clear success and error messages.

### Repository information

This repository is intended for portfolio purposes and focuses on my personal contributions to AquaConnect.

Some shared models and architectural components originate from the existing team project and are included to provide context for my implementation.

As this repository contains selected parts of a larger team project, it does not contain the complete application and cannot be run independently.

### Project status

Work in progress.

---

## Technologies

- C#
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- ASP.NET Core Identity
- Razor Views
- Mapster
- Bootstrap
- HTML
- CSS
- Git and GitHub
- Docker

## Architecture and development concepts

- MVC architecture
- Repository Pattern
- Unit of Work Pattern
- ViewModels
- Object mapping
- Role-based authorization
- Form validation
- Business logic
- Soft delete
- Asynchronous database operations

---

## Screenshots

### Training Group Management

#### Training group overview

![Training group overview](Screenshots/groepsleden-overzicht.png)

#### Available swimmers

![Available swimmers](Screenshots/beschikbare-zwemmers.png)

#### Swimmer details and trainer history

![Swimmer details](Screenshots/groepslid-details.png)

#### Remove a swimmer from a training group

![Remove swimmer](Screenshots/groepslid-verwijderen.png)

#### Successful removal

![Successful removal](Screenshots/groepslid-verwijderd.png)

### Competition Series Management

#### Competition series overview

![Competition series overview](Screenshots/wedstrijdreeksen-overzicht.png)

#### Filter competition series

![Filter competition series](Screenshots/wedstrijdreeksen-filter.png)

#### Selected competition with the option to add a series

![Selected competition](Screenshots/wedstrijdreeksen-gefilterd.png)

#### Add a competition series

![Add competition series](Screenshots/wedstrijdreeks-toevoegen.png)

#### Edit a competition series

![Edit competition series](Screenshots/wedstrijdreeks-bewerken.png)

#### Form validation

![Form validation](Screenshots/wedstrijdreeks-formulier-validatie.png)

#### Business rule validation

![Business rule validation](Screenshots/wedstrijdreeks-validatie.png)

---

## Author

**Kimberly Geeraths**

Second-year Programming student

Thomas More, Geel, Belgium
