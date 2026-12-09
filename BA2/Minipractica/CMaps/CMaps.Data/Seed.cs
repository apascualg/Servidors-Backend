using Microsoft.EntityFrameworkCore;
using Minipractica.Entitats;

namespace Minipractica.CMaps.Data.Entitats;

public class Seed
{
     public static void Aplicar(ModelBuilder mb)
     {
          // CREACION DE ZONAS
          mb.Entity<Zona>().HasData(
               // PAIS
               new Zona
               {
                    IdZona = 1,
                    Nom = "España",
                    Tipus = TipusZona.PAIS,
                    IdZonaPare = null,
               },
               // COMARCA
               new Zona
               { 
                    IdZona = 2,
                    Nom = "Valles Occidental",
                    Tipus = TipusZona.COMARCA,
                    // EL ID DE LA ZONA PADRE ES EL ID DE ESPAÑA
                    IdZonaPare = 1,
               },
               new Zona
               { 
                    IdZona = 3,
                    Nom = "Sabadell",
                    Tipus = TipusZona.MUNICIPI,
                    // EL ID DE LA ZONA PADRE ES EL ID DEL VALLES OCCIDENTAL
                    IdZonaPare = 2,
               },
               new Zona
               { 
                    IdZona = 4,
                    Nom = "Terrassa",
                    Tipus = TipusZona.MUNICIPI,
                    IdZonaPare = 2,
               },
               new Zona
               { 
                    IdZona = 5,
                    Nom = "Cerdanyola del Vallès",
                    Tipus = TipusZona.MUNICIPI,
                    IdZonaPare = 2,
               },
               // BARRIS DE SABADELL (IdZonaPare = 3)
               new Zona
               { 
                    IdZona = 6,
                    Nom = "Can Rull",
                    Tipus = TipusZona.BARRI,
                    IdZonaPare = 3,
               },
               new Zona
               { 
                    IdZona = 7,
                    Nom = "La Creu Alta",
                    Tipus = TipusZona.BARRI,
                    IdZonaPare = 3,
               },
               new Zona
               { 
                    IdZona = 8,
                    Nom = "Can Llong",
                    Tipus = TipusZona.BARRI,
                    IdZonaPare = 3,
               },
               // BARRIS DE TERRASSA (IdZonaPare = 4)
               new Zona
               {
                    IdZona = 9,
                    Nom = "Centre",
                    Tipus = TipusZona.BARRI,
                    IdZonaPare = 4,
               },
               new Zona
               {
                    IdZona = 10,
                    Nom = "Vallparadís",
                    Tipus = TipusZona.BARRI,
                    IdZonaPare = 4,
               },
               new Zona
               {
                    IdZona = 11,
                    Nom = "Ca n'Aurell",
                    Tipus = TipusZona.BARRI,
                    IdZonaPare = 4,
               },
               // BARRIS DE CERDANYOLA DEL VALLÈS (IdZonaPare = 5)
               new Zona
               {
                    IdZona = 12,
                    Nom = "Serraparera",
                    Tipus = TipusZona.BARRI,
                    IdZonaPare = 5,
               },
               new Zona
               {
                    IdZona = 13,
                    Nom = "Fontetes",
                    Tipus = TipusZona.BARRI,
                    IdZonaPare = 5,
               },
               new Zona
               {
                    IdZona = 14,
                    Nom = "Bellaterra",
                    Tipus = TipusZona.BARRI,
                    IdZonaPare = 5,
               }
               );
          mb.Entity<Usuari>().HasData(
               new Usuari
               {
                    UsuariID = 1,
                    NomUsuari = "Fulanito",
                    Email = "fulanito@example.com",
                    DataRegistre = new DateTime(2026, 10, 2, 9, 12, 0, DateTimeKind.Utc),
                    Karma = 6,
               },
               new Usuari
               {
                    UsuariID = 2,
                    NomUsuari = "Menganito",
                    Email = "menganito@example.com",
                    DataRegistre = new DateTime(2026, 10, 2, 9, 12, 0, DateTimeKind.Utc),
                    Karma = 6,
               },
               new Usuari
               {
                    UsuariID = 3,
                    NomUsuari = "Pepito",
                    Email = "pepito@example.com",
                    DataRegistre =  new DateTime(2026, 10, 2, 9, 12, 0, DateTimeKind.Utc),
                    Karma = 6,
               },
               new Usuari
               {
                    UsuariID = 4,
                    NomUsuari = "Juanito",
                    Email = "juanito@example.com",
                    DataRegistre = new DateTime(2026, 10, 2, 9, 12, 0, DateTimeKind.Utc),
                    Karma = 6,
               },
               new Usuari
               {
                    UsuariID = 5,
                    NomUsuari = "Manolito",
                    Email = "manolito@example.com",
                    DataRegistre = new DateTime(2026, 10, 2, 9, 12, 0, DateTimeKind.Utc),
                    Karma = 6,
               }
          );

          mb.Entity<LlocPublic>().HasData(

               new LlocPublic
               {
                    LlocID = 1,
                    Nom = "Boyberry",
                    Adreca = "Avinguda Ernest Lluch",
                    Tipus = TipusLloc.PUBLIC,
                    EsGratuit = false,
                    Preu = 15,
                    Accessible = false,
                    TeCanviador = false,
                    Unisex = false,
                    Horari = "20h a 4h",
                    Estat = Estat.ACTIU,
                    DataAlta = new DateTime(2026, 10, 2, 9, 12, 0, DateTimeKind.Utc),
                    ZonaId = 7,
                    IdCreador = 1,
                    Latitud = 41.5562,
                    Longitud = 2.1003,
               },
                              new LlocPublic
               {
                    LlocID = 2,
                    Nom = "Lavabos Parc de Catalunya",
                    Adreca = "Avinguda de Francesc Macià, Sabadell",
                    Tipus = TipusLloc.LAVABO,
                    EsGratuit = true,
                    Preu = 0m,
                    Accessible = true,
                    TeCanviador = true,
                    Unisex = true,
                    Horari = "08:00 - 21:00",
                    Estat = Estat.ACTIU,
                    DataAlta = new DateTime(2026, 10, 3, 10, 0, 0, DateTimeKind.Utc),
                    ZonaId = 6,
                    IdCreador = 2,
                    Latitud = 41.5540,
                    Longitud = 2.0928,
               },
               new LlocPublic
               {
                    LlocID = 3,
                    Nom = "Lavabos Estació Sabadell Nord",
                    Adreca = "Plaça d'Espanya, Sabadell",
                    Tipus = TipusLloc.ESTACIO,
                    EsGratuit = false,
                    Preu = 0.50m,
                    Accessible = true,
                    TeCanviador = true,
                    Unisex = false,
                    Horari = "05:30 - 23:30",
                    Estat = Estat.ACTIU,
                    DataAlta = new DateTime(2026, 10, 4, 11, 30, 0, DateTimeKind.Utc),
                    ZonaId = 7,
                    IdCreador = 3,
                    Latitud = 41.5572,
                    Longitud = 2.1014,
               },
               new LlocPublic
               {
                    LlocID = 4,
                    Nom = "Àrea verda Parc d'Odessa",
                    Adreca = "Ronda d'Europa, Sabadell",
                    Tipus = TipusLloc.PRAT,
                    EsGratuit = true,
                    Preu = 0m,
                    Accessible = true,
                    TeCanviador = false,
                    Unisex = true,
                    Horari = "24h",
                    Estat = Estat.ACTIU,
                    DataAlta = new DateTime(2026, 10, 5, 16, 15, 0, DateTimeKind.Utc),
                    ZonaId = 8,
                    IdCreador = 4,
                    Latitud = 41.5638,
                    Longitud = 2.0865,
               },
               new LlocPublic
               {
                    LlocID = 5,
                    Nom = "Lavabos FGC Terrassa Rambla",
                    Adreca = "Rambla d'Ègara, Terrassa",
                    Tipus = TipusLloc.ESTACIO,
                    EsGratuit = false,
                    Preu = 1.00m,
                    Accessible = true,
                    TeCanviador = true,
                    Unisex = false,
                    Horari = "06:00 - 23:00",
                    Estat = Estat.ACTIU,
                    DataAlta = new DateTime(2026, 10, 6, 8, 45, 0, DateTimeKind.Utc),
                    ZonaId = 9,
                    IdCreador = 5,
                    Latitud = 41.5629,
                    Longitud = 2.0089,
               },
               new LlocPublic
               {
                    LlocID = 6,
                    Nom = "Lavabo Públic Plaça Vella",
                    Adreca = "Plaça Vella, 1, Terrassa",
                    Tipus = TipusLloc.LAVABO,
                    EsGratuit = true,
                    Preu = 0m,
                    Accessible = true,
                    TeCanviador = true,
                    Unisex = true,
                    Horari = "09:00 - 21:00",
                    Estat = Estat.ACTIU,
                    DataAlta = new DateTime(2026, 10, 7, 12, 0, 0, DateTimeKind.Utc),
                    ZonaId = 9,
                    IdCreador = 1,
                    Latitud = 41.5632,
                    Longitud = 2.0112,
               },
               new LlocPublic
               {
                    LlocID = 7,
                    Nom = "Vestidors Piscina Vallparadís",
                    Adreca = "Carrer de Salmerón, Terrassa",
                    Tipus = TipusLloc.VESTIDOR,
                    EsGratuit = true,
                    Preu = 0m,
                    Accessible = true,
                    TeCanviador = true,
                    Unisex = false,
                    Horari = "10:00 - 20:00",
                    Estat = Estat.ACTIU,
                    DataAlta = new DateTime(2026, 10, 8, 14, 20, 0, DateTimeKind.Utc),
                    ZonaId = 10,
                    IdCreador = 2,
                    Latitud = 41.5645,
                    Longitud = 2.0176,
               },
               new LlocPublic
               {
                    LlocID = 8,
                    Nom = "Benzinera Carretera de Martorell",
                    Adreca = "Carretera de Martorell, 45, Terrassa",
                    Tipus = TipusLloc.GASOLINERA,
                    EsGratuit = true,
                    Preu = 0m,
                    Accessible = false,
                    TeCanviador = false,
                    Unisex = true,
                    Horari = "06:00 - 22:00",
                    Estat = Estat.ACTIU,
                    DataAlta = new DateTime(2026, 10, 9, 18, 0, 0, DateTimeKind.Utc),
                    ZonaId = 11,
                    IdCreador = 3,
                    Latitud = 41.5588,
                    Longitud = 2.0035,
               },
               new LlocPublic
               {
                    LlocID = 9,
                    Nom = "Zona boscosa Bosc de Can Deu",
                    Adreca = "Carrer de la Prada, Sabadell",
                    Tipus = TipusLloc.BOSC,
                    EsGratuit = true,
                    Preu = 0m,
                    Accessible = false,
                    TeCanviador = false,
                    Unisex = true,
                    Horari = "24h",
                    Estat = Estat.PENDENT_REVISIO,
                    DataAlta = new DateTime(2026, 10, 10, 9, 30, 0, DateTimeKind.Utc),
                    ZonaId = 8,
                    IdCreador = 4,
                    Latitud = 41.5735,
                    Longitud = 2.0832,
               },
               new LlocPublic
               {
                    LlocID = 10,
                    Nom = "Lavabo Antic Parc Vallparadís",
                    Adreca = "Passeig del Parc, Terrassa",
                    Tipus = TipusLloc.PUBLIC,
                    EsGratuit = true,
                    Preu = 0m,
                    Accessible = true,
                    TeCanviador = false,
                    Unisex = true,
                    Horari = "Tancat temporalment",
                    Estat = Estat.TANCAT,
                    DataAlta = new DateTime(2026, 10, 11, 17, 10, 0, DateTimeKind.Utc),
                    ZonaId = 10,
                    IdCreador = 5,
                    Latitud = 41.5622,
                    Longitud = 2.0185,
               }
          );

         
          mb.Entity<Ressenya>().HasData(
               new Ressenya
               {
                    IdRessenya = 1,
                    LlocId = 1,
                    UsuariId = 2,
                    Neteja = 5,
                    Olor = 5,
                    Privacitat = 1,
                    Comentari = "Me encanta, repetiría",
                    Data = new DateTime(2026, 10, 11, 17, 10, 0, DateTimeKind.Utc),
               },
               new Ressenya
               {
                    IdRessenya = 2,
                    LlocId = 1,
                    UsuariId = 3,
                    Neteja = 4,
                    Olor = 4,
                    Privacitat = 2,
                    Comentari = "Buen ambiente y limpio, aunque poca privacidad",
                    Data = new DateTime(2026, 10, 12, 22, 15, 0, DateTimeKind.Utc),
               },
               // LlocID = 2 (4 reseñas, creador = 2)
               new Ressenya
               {
                    IdRessenya = 3,
                    LlocId = 2,
                    UsuariId = 1,
                    Neteja = 5,
                    Olor = 4,
                    Privacitat = 5,
                    Comentari = "Muy bien cuidados y accesibles para todo el mundo",
                    Data = new DateTime(2026, 10, 13, 10, 30, 0, DateTimeKind.Utc),
               },
               new Ressenya
               {
                    IdRessenya = 4,
                    LlocId = 2,
                    UsuariId = 3,
                    Neteja = 4,
                    Olor = 4,
                    Privacitat = 4,
                    Comentari = "Correctos para estar en un parque muy concurrido",
                    Data = new DateTime(2026, 10, 14, 16, 45, 0, DateTimeKind.Utc),
               },
               new Ressenya
               {
                    IdRessenya = 5,
                    LlocId = 2,
                    UsuariId = 4,
                    Neteja = 3,
                    Olor = 3,
                    Privacitat = 4,
                    Comentari = "Por la tarde a veces falta papel",
                    Data = new DateTime(2026, 10, 15, 19, 20, 0, DateTimeKind.Utc),
               },
               new Ressenya
               {
                    IdRessenya = 6,
                    LlocId = 2,
                    UsuariId = 5,
                    Neteja = 5,
                    Olor = 5,
                    Privacitat = 5,
                    Comentari = "De los mejores lavabos públicos de Sabadell",
                    Data = new DateTime(2026, 10, 16, 11, 5, 0, DateTimeKind.Utc),
               },
               // LlocID = 3 (creador = 3)
               new Ressenya
               {
                    IdRessenya = 7,
                    LlocId = 3,
                    UsuariId = 1,
                    Neteja = 4,
                    Olor = 3,
                    Privacitat = 4,
                    Comentari = "Cuesta 50 céntimos pero suele estar bastante limpio",
                    Data = new DateTime(2026, 10, 17, 8, 50, 0, DateTimeKind.Utc),
               },
               new Ressenya
               {
                    IdRessenya = 8,
                    LlocId = 3,
                    UsuariId = 2,
                    Neteja = 3,
                    Olor = 2,
                    Privacitat = 4,
                    Comentari = "En hora punta se nota el uso, pero cumple",
                    Data = new DateTime(2026, 10, 18, 18, 10, 0, DateTimeKind.Utc),
               },
               // LlocID = 4 (creador = 4)
               new Ressenya
               {
                    IdRessenya = 9,
                    LlocId = 4,
                    UsuariId = 1,
                    Neteja = 4,
                    Olor = 5,
                    Privacitat = 2,
                    Comentari = "Zona tranquila y aire libre, poca intimidad de día",
                    Data = new DateTime(2026, 10, 19, 13, 0, 0, DateTimeKind.Utc),
               },
               new Ressenya
               {
                    IdRessenya = 10,
                    LlocId = 4,
                    UsuariId = 5,
                    Neteja = 3,
                    Olor = 4,
                    Privacitat = 3,
                    Comentari = "Bien para un apuro dando un paseo",
                    Data = new DateTime(2026, 10, 20, 17, 40, 0, DateTimeKind.Utc),
               },
               // LlocID = 5 (creador = 5)
               new Ressenya
               {
                    IdRessenya = 11,
                    LlocId = 5,
                    UsuariId = 2,
                    Neteja = 5,
                    Olor = 5,
                    Privacitat = 5,
                    Comentari = "Impecables, vale la pena pagar el euro",
                    Data = new DateTime(2026, 10, 21, 9, 15, 0, DateTimeKind.Utc),
               },
               new Ressenya
               {
                    IdRessenya = 12,
                    LlocId = 5,
                    UsuariId = 4,
                    Neteja = 4,
                    Olor = 4,
                    Privacitat = 5,
                    Comentari = "Muy limpios y con cambiador en buen estado",
                    Data = new DateTime(2026, 10, 22, 14, 30, 0, DateTimeKind.Utc),
               },
               // LlocID = 6 (creador = 1)
               new Ressenya
               {
                    IdRessenya = 13,
                    LlocId = 6,
                    UsuariId = 3,
                    Neteja = 3,
                    Olor = 3,
                    Privacitat = 4,
                    Comentari = "Muy céntrico y gratuito, limpieza normal",
                    Data = new DateTime(2026, 10, 23, 12, 20, 0, DateTimeKind.Utc),
               },
               new Ressenya
               {
                    IdRessenya = 14,
                    LlocId = 6,
                    UsuariId = 5,
                    Neteja = 2,
                    Olor = 2,
                    Privacitat = 3,
                    Comentari = "Necesitaría limpieza más frecuente los fines de semana",
                    Data = new DateTime(2026, 10, 24, 20, 0, 0, DateTimeKind.Utc),
               },
               // LlocID = 7 (creador = 2)
               new Ressenya
               {
                    IdRessenya = 15,
                    LlocId = 7,
                    UsuariId = 4,
                    Neteja = 4,
                    Olor = 4,
                    Privacitat = 5,
                    Comentari = "Vestuarios amplios y muy bien mantenidos",
                    Data = new DateTime(2026, 10, 25, 15, 45, 0, DateTimeKind.Utc),
               }
          );
          
          
     }
}