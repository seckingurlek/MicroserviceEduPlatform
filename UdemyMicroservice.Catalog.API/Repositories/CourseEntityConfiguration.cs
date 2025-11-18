using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MongoDB.Driver.Core.Misc;
using MongoDB.EntityFrameworkCore.Extensions;
using System.Reflection.Emit;
using UdemyMicroservice.Catalog.API.Features.Courses;

namespace UdemyMicroservice.Catalog.API.Repositories
{
    public class CourseEntityConfiguration: IEntityTypeConfiguration<Course>
    {
        public void Configure(EntityTypeBuilder<Course> builder)
        {
            //collection tablo ismi -document satır ismi -field ise sütun ismi
            {
                builder.ToCollection("courses");
                builder.HasKey(x => x.Id);
                builder.Property(x => x.Id).ValueGeneratedNever();
                builder.Property(x => x.Name).HasElementName("name").HasMaxLength(100);
                builder.Property(x => x.Description).HasElementName("description").HasMaxLength(1000);
                builder.Property(x => x.Created).HasElementName("created");
                builder.Property(x => x.UserId).HasElementName("userId");
                builder.Property(x => x.Picture).HasElementName("imageUrl").HasMaxLength(200);
                builder.Property(x => x.CategoryId).HasElementName("categoryId");
                builder.Ignore(x => x.Category);


                builder.OwnsOne(c => c.Feature, feature =>
                {
                    feature.HasElementName("feature");
                    feature.Property(x => x.Duration).HasElementName("duration");
                    feature.Property(x => x.Rating).HasElementName("rating");
                    feature.Property(x => x.EducatorFullName).HasElementName("educatorFullName").HasMaxLength(100);

                });
            }
        }
      
    }
}
