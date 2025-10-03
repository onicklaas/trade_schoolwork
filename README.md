C# Trading System

Detta är ett C# program där användare ska kunna skapa konto, lägga till items och kunna skicka trade requests till varandra

#Funktioner

-Skapa ett användarkonto
-Visa inventory och hantera det
-Skicka trades samt ta emot trades
-Acceptera eller neka en trade

#Hur man kör programmet

-Öppna terminalen
-Skriv in dotnet run
-Skapa ett konto
-Logga in på kontot
-Välj utifrån menyval
-Skapa ett item
-Börja tradea med andra användare

#Förbättringar

-Mer strukturerad kod
-Göra så man faktiskt kan tradea items
-Göra en trade historik där varje användare kan se sin trade historik
-Fixa allt som kan krascha programmet

#Implementationsval

-Kompostion
-Jag använde mig utav Classer, detta gjorde det enklare för mig att kunna implementera alla delar, så som Users, Trades, Items. 
Jag kände att använda Kompostion istället för Inheritance skulle göra mitt arbete lättare, genom att använda kompostion kunde jag låta varje användare ha sina egna items, låta varje trade ha sin egna föremål.

#Skapad av
Nicklas Valdemarsson