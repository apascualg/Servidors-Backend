using CMaps.Api.Dtos;
using Minipractica.CMaps.Data.Serveis;
using Minipractica.Entitats;

namespace CMaps.Api;

public static class Mapejador
{
    public static LlocResumDTO ALlocResum(LlocPublic l)
    {
        double? notaMitjana = l.Ressenyes.Any()
            ? l.Ressenyes.Average(r => (r.Neteja + r.Olor + r.Privacitat) / 3.0)
            : null;

        return new LlocResumDTO(
            l.LlocID,
            l.Nom,
            l.Latitud,
            l.Longitud,
            l.Tipus,
            l.EsGratuit,
            l.Accessible,
            notaMitjana,
            l.Ressenyes.Count
        );
    }

    public static LlocDetallDTO ALlocDetall(LlocPublic l, LlocService.Mitjanes m) => new(
        l.LlocID,
        l.Nom,
        l.Adreca,
        l.Latitud,
        l.Longitud,
        l.Tipus,
        l.EsGratuit,
        l.Preu,
        l.Accessible,
        l.TeCanviador,
        l.Unisex,
        l.Horari,
        l.Estat,
        l.DataAlta,
        l.ZonaId,
        l.Zona.Nom,
        l.IdCreador,
        l.Creador.NomUsuari,
        m,
        l.Ressenyes.Count,
        []
    );

    public static RessenyaDTO ARessenya(Ressenya r) => new(
        r.IdRessenya,
        r.LlocId,
        r.UsuariId,
        r.Usuari.NomUsuari,
        r.Neteja,
        r.Olor,
        r.Privacitat,
        r.Comentari,
        r.Data,
        0,
        0,
        null
    );

    public static UsuariDTO AUsuari(UsuariService.UsuariResum u) => new(
        u.Usuari.UsuariID,
        u.Usuari.NomUsuari,
        u.Usuari.DataRegistre,
        u.Usuari.Karma,
        u.NumRessenyes,
        u.NumLlocsCreats
    );
}