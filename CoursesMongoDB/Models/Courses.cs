using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace CoursesMongoDB.Models
{
    public class Courses
    {
        [BsonId]  //binary Json id, berättar för mongo db att detta är primary key 
        [BsonRepresentation(BsonType.ObjectId)]  //behandla id som string i MongoDb
        public string Id { get; set; }  //primary key 
        public string Name { get; set; }
        public string Description { get; set; }
        public string Link { get; set; }
        public string Category { get; set; }


    }
}
