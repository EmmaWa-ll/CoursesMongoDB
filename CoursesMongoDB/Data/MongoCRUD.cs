using CoursesMongoDB.Models;
using MongoDB.Driver;
using MongoDB.Driver.Linq;

namespace CoursesMongoDB.Data
{
    public class MongoCRUD
    {


        private IMongoDatabase db;

        public MongoCRUD(string database)
        {
            var client = new MongoClient(); //kopplingen till databsen
            db = client.GetDatabase(database);  //skicka in namet på datasen du vill jobba med här
        }


        //CREATE - ADD
        public async Task<Courses> AddCourse(string collectionToUse, Courses course)
        {
            var collection = db.GetCollection<Courses>(collectionToUse);
            await collection.InsertOneAsync(course);
            return course;
        }


        //GET ALL
        public async Task<List<Courses>> GetAllCourses(string collectionToUse)
        {
            var collection = db.GetCollection<Courses>(collectionToUse);
            var courses = await collection.AsQueryable().ToListAsync();  //AsQuery = gör om alla object till en lista
            return courses;
        }

        //GET BY ID
        public async Task<Courses> GetCourse(string collectionToUse, string id)
        {
            var collection = db.GetCollection<Courses>(collectionToUse);
            var course = await collection.Find(x => x.Id == id).FirstOrDefaultAsync();
            return course;
        }


        //UPDATE
        public async Task<Courses> UpdateCourse(string collectionToUse, string id, Courses updatedCourse)
        {
            var collection = db.GetCollection<Courses>(collectionToUse);

            updatedCourse.Id = id;
            var result = await collection.ReplaceOneAsync(x => x.Id == id, updatedCourse); //vad villl du byta ut _> till vad

            if (result.MatchedCount == 0)
            {
                return null;
            }
            return updatedCourse;
        }


        //DELETE
        public async Task<string> DeleteCourse(string collectionToUse, string id)
        {
            var collection = db.GetCollection<Courses>(collectionToUse);
            await collection.DeleteOneAsync(x => x.Id == id);
            return "Course was deleted...";
        }







        //private IMongoDatabase db;  //databsen

        //public MongoCRUD(string database)
        //{
        //    var client = new MongoClient();  //om tom kopplas till localhost
        //    db = client.GetDatabase(database);
        //}

        ////CREATE - ADD
        //public async Task<List<Courses>> AddCourses(string table, Courses course)  
        //{
        //    var collection = db.GetCollection<Courses>(table);  //lägger en kpoppling till coreect databas -> 
        //    await collection.InsertOneAsync(course);
        //    return collection.AsQueryable().ToList();
        //}

    }
}
