using final_bouquet.DTO;
using final_bouquet.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web;
using System.Web.Http;

namespace final_bouquet.Controllers
{
    public class BouquetController : ApiController
    {
        private BouquetDbContex db;
        public BouquetController()
        {
            db = new BouquetDbContex();
        }


        [HttpGet]
        [Route("api/getAll")]
        public IHttpActionResult GetBouquet()
        {
            var bouquet = db.bouquets.Select(b => new BouquetDto
            {
                BouquetID = b.BouquetId,
                Name = b.Name,
                Description = b.Description,
                DeliveryDate = b.DeliveryDate,
                TotalPrice = b.TotalPrice,
                Picture = b.picture,
                Paid = b.Paid,
                Flowers = b.BouquetFlowers.Select(bf => new FlowerItemDto
                {
                    FlowerItemID = bf.FlowerId,
                    Name = bf.Flower.Name,
                    Color = bf.Flower.Color,
                    UnitPrice = bf.Flower.UnitPrice,
                    Quantity = bf.Quantity
                }).ToList(),

            });
            return Ok(bouquet);
        }
        [HttpGet]
        [Route("api/get/{id}")]
        public IHttpActionResult GetBouquetById(int id)
        {
            var bouquet = db.bouquets
                .Include("BouquetFlowers.Flower")
                .FirstOrDefault(b => b.BouquetId == id);

            if (bouquet == null)
                return NotFound();

            var bouquetDto = new BouquetDto
            {
                BouquetID = bouquet.BouquetId,
                Name = bouquet.Name,
                Description = bouquet.Description,
                Picture = bouquet.picture,
                DeliveryDate = bouquet.DeliveryDate,
                Paid = bouquet.Paid,
                TotalPrice = bouquet.TotalPrice,
                Flowers = bouquet.BouquetFlowers.Select(bf => new FlowerItemDto
                {
                    FlowerItemID = bf.FlowerId,
                    Name = bf.Flower.Name,
                    Color = bf.Flower.Color,
                    UnitPrice = bf.Flower.UnitPrice,
                    Quantity = bf.Quantity
                }).ToList()
            };

            return Ok(bouquetDto);
        }


        [HttpPost]
        [Route("api/post")]
        public IHttpActionResult PostBouquet(BouquetDto bouquetDto)
        {
            if (bouquetDto == null)
                return BadRequest("Invalid bouquet data.");

            string picturePath = string.IsNullOrEmpty(bouquetDto.Picture)? null
            : "/Images/" + Path.GetFileName(bouquetDto.Picture);

            var bouquet = new Bouquet
            {
                Name = bouquetDto.Name,
                Description = bouquetDto.Description,
                picture = picturePath,
                DeliveryDate = bouquetDto.DeliveryDate,
                Paid = bouquetDto.Paid,
                TotalPrice = 0,
                BouquetFlowers = new List<BouquetFlower>()
            };

            decimal totalPrice = 0;

            foreach (var flowerDto in bouquetDto.Flowers)
            {
                var existingFlower = db.flowers
                                    .FirstOrDefault(f => f.Name.ToLower() == flowerDto.Name.ToLower()
                                    && f.Color.ToLower() == flowerDto.Color.ToLower());


                if (existingFlower != null)
                {
                    existingFlower.UnitPrice = flowerDto.UnitPrice;
                    db.Entry(existingFlower).State = System.Data.Entity.EntityState.Modified;
                }
                else
                {
                    existingFlower = new Flower
                    {
                        Name = flowerDto.Name,
                        Color = flowerDto.Color,
                        UnitPrice = flowerDto.UnitPrice
                    };
                    db.flowers.Add(existingFlower);
                    db.SaveChanges();
                }

                var bouquetFlower = new BouquetFlower
                {
                    FlowerId = existingFlower.FlowerId,
                    Quantity = flowerDto.Quantity,
                    Price = flowerDto.Quantity * existingFlower.UnitPrice
                };

                bouquet.BouquetFlowers.Add(bouquetFlower);
                totalPrice += bouquetFlower.Price;
            }

            bouquet.TotalPrice = totalPrice;

            db.bouquets.Add(bouquet);
            db.SaveChanges();

            return Ok(new { Message = "Bouquet added/updated successfully.", BouquetId = bouquet.BouquetId });
        }
        [HttpPost]
        [Route("api/upload")]
        public IHttpActionResult UploadImage()
        {
            var httpRequest = HttpContext.Current.Request;

            if (httpRequest.Files.Count == 0)
                return BadRequest("No file uploaded.");

            var postedFile = httpRequest.Files[0];
            if (postedFile == null || postedFile.ContentLength == 0)
                return BadRequest("Invalid file.");

            var imagesPath = HttpContext.Current.Server.MapPath("~/Images");
            if (!Directory.Exists(imagesPath))
                Directory.CreateDirectory(imagesPath);

            var fileName = Path.GetFileName(postedFile.FileName);
            var filePath = Path.Combine(imagesPath, fileName);

            postedFile.SaveAs(filePath);

            var dbPath = "/Images/" + fileName;

            return Ok(new { Message = "File uploaded successfully", Path = dbPath });
        }





        [HttpPut]
        [Route("api/put/{id}")]
        public IHttpActionResult PutBouquet(int id, BouquetDto bouquetDto)
        {
            if (bouquetDto == null)
                return BadRequest("Invalid bouquet data.");

            var bouquet = db.bouquets
                .Include("BouquetFlowers")
                .FirstOrDefault(b => b.BouquetId == id);

            if (bouquet == null)
                return NotFound();

            bouquet.Name = bouquetDto.Name;
            bouquet.Description = bouquetDto.Description;
            //bouquet.picture = bouquetDto.Picture;
            bouquet.picture = string.IsNullOrEmpty(bouquetDto.Picture)
            ? bouquet.picture  
            : "/Images/" + Path.GetFileName(bouquetDto.Picture);
            bouquet.DeliveryDate = bouquetDto.DeliveryDate;
            bouquet.Paid = bouquetDto.Paid;

            var oldFlowers = db.bouquetFlowers.Where(bf => bf.BouquetId == bouquet.BouquetId).ToList();
            db.bouquetFlowers.RemoveRange(oldFlowers);

            decimal totalPrice = 0;

            foreach (var flowerDto in bouquetDto.Flowers)
            {
                var existingFlower = db.flowers
                    .FirstOrDefault(f => f.Name.ToLower() == flowerDto.Name.ToLower()
                                      && f.Color.ToLower() == flowerDto.Color.ToLower());

                if (existingFlower != null)
                {
                    existingFlower.UnitPrice = flowerDto.UnitPrice;
                    db.Entry(existingFlower).State = System.Data.Entity.EntityState.Modified;
                }
                else
                {
                    existingFlower = new Flower
                    {
                        Name = flowerDto.Name,
                        Color = flowerDto.Color,
                        UnitPrice = flowerDto.UnitPrice
                    };
                    db.flowers.Add(existingFlower);
                    db.SaveChanges();
                }

                var bouquetFlower = new BouquetFlower
                {
                    FlowerId = existingFlower.FlowerId,
                    Quantity = flowerDto.Quantity,
                    Price = flowerDto.Quantity * existingFlower.UnitPrice
                };

                bouquet.BouquetFlowers.Add(bouquetFlower);
                totalPrice += bouquetFlower.Price;
            }

            bouquet.TotalPrice = totalPrice;

            db.Entry(bouquet).State = System.Data.Entity.EntityState.Modified;
            db.SaveChanges();

            return Ok(new { Message = "Bouquet updated successfully.", BouquetId = bouquet.BouquetId });
        }
        [HttpDelete]
        [Route("api/delete/{id}")]
        public IHttpActionResult DeleteBouquet(int id)
        {
            var bouquet = db.bouquets
                .Include("BouquetFlowers")
                .FirstOrDefault(b => b.BouquetId == id);

            if (bouquet == null)
                return NotFound();

            // Remove related BouquetFlowers first
            db.bouquetFlowers.RemoveRange(bouquet.BouquetFlowers);

            // Remove bouquet
            db.bouquets.Remove(bouquet);
            db.SaveChanges();

            return Ok(new { Message = "Bouquet deleted successfully.", BouquetId = id });
        }




    }
}
