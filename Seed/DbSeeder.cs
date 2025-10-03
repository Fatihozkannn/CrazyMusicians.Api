using CrazyMusicians.Api.Data;
using CrazyMusicians.Api.Models;

namespace CrazyMusicians.Api.Seed;

public static class DbSeeder
{
    public static void Seed(AppDbContext context)
    {
        if (context.Musicians.Any()) return;

        var list = new List<Musician>
        {
            new() { Name = "Ahmet Çalgı", Profession = "Famous Instrument Player", FunFeature = "Always plays the wrong note but it's very entertaining" },
            new() { Name = "Zeynep Melodi", Profession = "Popular Melody Writer", FunFeature = "Her songs are misunderstood but very popular" },
            new() { Name = "Cemil Akor", Profession = "Crazy Accompanist", FunFeature = "Changes chords often and is surprisingly talented" },
            new() { Name = "Fatma Nota", Profession = "Surprise Note Producer", FunFeature = "Always prepares surprises while producing notes" },
            new() { Name = "Hasan Ritim", Profession = "Rhythm Beast", FunFeature = "Makes every rhythm in his own style, never follows but it's funny" },
            new() { Name = "Elif Armoni", Profession = "Harmony Master", FunFeature = "Sometimes plays harmonies wrong, but very creative" },
            new() { Name = "Ali Perde", Profession = "Fret Specialist", FunFeature = "Plays each fret differently, always surprising" },
            new() { Name = "Ayşe Rezonans", Profession = "Resonance Expert", FunFeature = "Expert in resonance, sometimes very noisy" },
            new() { Name = "Murat Ton", Profession = "Tuning Enthusiast", FunFeature = "Tonal differences are sometimes funny and quite interesting" },
            new() { Name = "Selin Akor", Profession = "Chord Wizard", FunFeature = "When she changes chords she creates a magical atmosphere" }
        };

        context.Musicians.AddRange(list);
        context.SaveChanges();
    }
}
