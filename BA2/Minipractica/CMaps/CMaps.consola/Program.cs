using Minipractica.CMaps.Data.Entitats;

using var ctx = new CMapsContext();
ctx.Database.EnsureCreated();
List<LlocPublic> Elements, int Total