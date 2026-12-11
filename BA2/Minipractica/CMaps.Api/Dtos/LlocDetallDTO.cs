using Minipractica;
using Minipractica.CMaps.Data.Serveis;

namespace CMaps.Api.Dtos;

public record LlocDetallDTO(
    int Id,
    string Nom,
    string Adreca,
    double Latitud,
    double Longitud,
    TipusLloc Tipus,
    bool EsGratuit,
    decimal Preu,
    bool Accessible,
    bool TeCanviador,
    bool Unisex,
    string Horari,
    Estat Estat,
    DateTime DataAlta,
    int ZonaId,
    string ZonaNom,
    int IdCreador,
    string CreadorNom,
    LlocService.Mitjanes Mitjanes,
    int NumRessenyes,
    string[] Etiquetes);