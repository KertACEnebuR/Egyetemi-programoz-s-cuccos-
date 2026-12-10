using HSZF.Data;
using HSZF.Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace HSZF.Repository
{
    public class MovieRepository : IMovieRepository
    {
        private MovieContext context;
        private JsonSerializerOptions options;

        public MovieRepository()
        {
            this.context = new MovieContext();
            options = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.Preserve,
                PropertyNameCaseInsensitive = true,
                WriteIndented = true,
                IncludeFields = false,
                MaxDepth = 1024
            };
        }

        public IQueryable<Movie> GetMovies()
        {
            return this.context.Movies.Include(x => x.Director).Include(x => x.Roles).Include(x => x.Actors);
        }

        public void RemoveMovie(Movie movie)
        {
            var m = this.context.Movies.FirstOrDefault(x => x.Id.Equals(movie.Id));
            if (m != null)
            {
                this.context.Movies.Remove(movie);
                this.context.SaveChanges();
            }
        }

        public void UpdateMovie(Movie movie)
        {
            var m = this.context.Movies.FirstOrDefault(x => x.Id.Equals(movie.Id));
            if (m != null)
            {
                m.Actors = movie.Actors;
                m.Director = movie.Director;
                m.Roles = movie.Roles;
                m.DirectorId = movie.DirectorId;
                m.Rating = movie.Rating;
                m.ReleaseDate = movie.ReleaseDate;
                m.Title = movie.Title;
            }
        }

        public void CreateMovie(Movie movie)
        {
            this.context.Movies.Add(movie);
            this.context.SaveChanges();
        }


        public void Import(string path)
        {
            context.ChangeTracker.LazyLoadingEnabled = false;
            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
            var loadedMovies = JsonSerializer.Deserialize<List<Movie>>(File.ReadAllText(path), options);

            foreach (var movie in loadedMovies) //ez azért kell, mert az ID nem érdekes, majd a nav property megoldja
            {
                movie.Id = 0;
                movie.DirectorId = 0;
                movie.Director.Id = 0;

                foreach (var role in movie.Roles)
                {
                    role.Id = 0;
                    role.MovieId = 0;
                    role.ActorId = 0;
                    role.Actor.Id = 0;
                }
            }

            context.Movies.AddRange(loadedMovies);

            context.SaveChanges();
            context.ChangeTracker.LazyLoadingEnabled = true;
        }

        public void Export(string path)
        {
            var movies = context.Movies
               .Include(m => m.Director)
               .Include(m => m.Roles).ThenInclude(r => r.Actor)
               .AsNoTracking()
               .ToList();

            File.WriteAllText(path, JsonSerializer.Serialize(movies, options));
        }
    }
}
