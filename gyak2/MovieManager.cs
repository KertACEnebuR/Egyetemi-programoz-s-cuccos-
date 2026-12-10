using HSZF.Data;
using HSZF.Data.Entities;
using HSZF.Repository;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace HSZF
{
    public class MovieManager
    {
        IMovieRepository repository;
        public MovieManager(IMovieRepository repository)
        {
            this.repository = repository;
        }

        public void ReadFile(string path = "movies.json")
        {
            //json fájból beolvassa a 100 filmet, hogy tudjatok min lekérdezni
            this.repository.Import(path);
        }

        public void SaveFile(string path)
        {
            this.repository.Export(path);
        }

        public List<Movie> GetMovies()
        {
            return this.repository.GetMovies().ToList();
        }

        //feladat.txt-ben leírt feladatokat itt kellene megoldani

        //1
        public List<Movie> Best()
        {
            var max = this.repository.GetMovies().MaxBy(x => x.Rating); //1 lekérdezés
            if (max == null)
                throw new Exception();
            return this.repository.GetMovies().Where(x => x.Rating == max.Rating).ToList(); //2 lekérdezés
        }

        public List<Movie> Best2()
        {
            var list = this.repository.GetMovies().ToList(); //1 lekérdezés
            var max = list.MaxBy(x => x.Rating);
            if (max == null)
                throw new Exception();
            return list.Where(x => x.Rating == max.Rating).ToList();
        }

        //2
        public List<Movie> Director(string directorName)
        {
            return this.repository.GetMovies().Where(x => x.Director.Name.Equals(directorName)).ToList();
        }

        //3
        public List<Tuple<string, DateTime?>> GetMoviesShort()
        {
            return this.GetMovies().Select(x => Tuple.Create(x.Title, x.ReleaseDate)).ToList();
        }

        public List<ValueTuple<string, DateTime?>> GetMoviesShort2()
        {
            return this.GetMovies().Select(x => new ValueTuple<string, DateTime?>(x.Title, x.ReleaseDate)).ToList();
        }

        public List<(string Title, DateTime? ReleaseDate)> GetMoviesShort3()
        {
            return this.GetMovies()
                .Select(x => new { x.Title, x.ReleaseDate })
                .AsEnumerable()
                .Select(x => (x.Title, x.ReleaseDate))
                .ToList();
        }

        //4
        public bool AllBetter(double rating)
        {
            return this.GetMovies().All(x => x.Rating >= rating); //> is tökéletes, nem veszünk rajta össze
        }

        //5
        public Movie? BestInIntervall(DateTime from, DateTime to)
        {
            return this.GetMovies().Where(x => x.ReleaseDate >= from && x.ReleaseDate <= to).MaxBy(x => x.Rating);
        }

        //6
        public List<Movie> WorstThree()
        {
            return this.GetMovies().OrderByDescending(x => x.Rating).TakeLast(3).ToList();
        }

        public List<Movie> WorstThree2()
        {
            return this.GetMovies().OrderBy(x => x.Rating).Take(3).ToList();
        }

        //7.
        public bool IsOnlyOneMovie(double rating)
        {
            return this.GetMovies().SingleOrDefault(x => x.Rating == rating) is not null;
        }

        public List<Movie> BetterThanAvg()
        {
            //double avg = this.repository.GetMovies().Average(x => x.Rating);

            //return this.repository.GetMovies().Where(x => x.Rating > avg).ToList();


            var data = this.repository.GetMovies().ToList();
            var avg = data.Average(x => x.Rating);

            return data.Where(x => avg > x.Rating).ToList();
        }

        public bool WithoutRole()
        {
            return this.repository.GetMovies().Any(x => x.Roles.Count() == 0);
            //return !this.repository.GetMovies().All(x =>  x.Roles != null && x.Roles.Count() > 0);
        }

        public List<(string Name, int Count)> MostRoles()
        {
            var q = this.repository.GetMovies()
                .SelectMany(x => x.Roles)
                .GroupBy(x => new 
                {
                    x.ActorId,
                    x.Actor.Name
                }
                )
                .Select(s => new
                {
                    s.Key.ActorId,
                    s.Key.Name,
                    Count = s.Select(c => c.RoleName).Distinct().Count()
                })
                .ToList();

            var q2 = q.MaxBy(x => x.Count);//egy legjobb

            var max = q.Max(x => x.Count);

            return q.Where(x => x.Count == max)
                .Select(s => new ValueTuple<string, int>(s.Name, s.Count))
                .ToList();           
        }

        public List<(string DirectorName, int Count)> WorkedWithMostActor()
        {
            var q = this.repository.GetMovies()
                .SelectMany(x => x.Roles, (x, r) => new
                {
                    D_Id = x.DirectorId,
                    D_Name = x.Director.Name,
                    A_Name = r.Actor.Name
                })
                .GroupBy(y => new 
                {
                    Id = y.D_Id, 
                    Name = y.D_Name
                })
                .Select(k => new ValueTuple<string, int>(k.Key.Name, k.Select(y => y.A_Name).Distinct().Count()))
                .ToList();

            var max = q.Max(x => x.Item2);
            return q.Where(x => x.Item2 == max).ToList();
        }

        //public List<(string, string, int)> ActorPairs()
        //{
        //    var q = this.repository.GetMovies()
        //        .SelectMany(x => x.Roles, (x, r) => new
        //        {
        //            Movie = x,
        //            R1 = r
        //        })
        //        .SelectMany(y => y.Movie.Roles, (y, r2) => new
        //        {
        //            MovieId = y.Movie.Id,
        //            Actor1Id = y.R1.Id,
        //            Actor1Name = y.R1.Actor.Name,
        //            Actor2Id = r2.Id,
        //            Actor2Name = r2.Actor.Name
        //        })
        //        .Where(x => x.Actor1Id < x.Actor2Id)
        //        .GroupBy(g => new
        //        {
        //            A1Id = g.Actor1Id,
        //            A2Id = g.Actor2Id,
        //            A1Name = g.Actor1Name,
        //            A2Name = g.Actor2Name
        //        })
        //        .Select(u => new 
        //        {
        //            Actor1Name = u.Key.A1Name, 
        //            Actor2Name = u.Key.A2Name, 
        //            Count = u.Select(a => a.MovieId).Distinct().Count() 
        //        })
        //        .Where(t => t.Count > 1)
        //        .OrderByDescending(x => x.Count)
        //        .Select(s => new ValueTuple<string, string, int>(s.Actor1Name, s.Actor2Name, s.Count));

            
        //}
    }
}
