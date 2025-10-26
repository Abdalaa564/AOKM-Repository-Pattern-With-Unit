using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using RepositoryPatternWithUOW.Core.Consts;
using RepositoryPatternWithUOW.Core;
using RepositoryPatternWithUOW.Core.DTOs;
using RepositoryPatternWithUOW.Core.Interfaces;
using RepositoryPatternWithUOW.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AOKM_Repository_Pattern_With_Unit.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public BooksController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        //private readonly IBaseRepository<Book> _booksRepository;
        //public BooksController(IBaseRepository<Book> booksRepository)
        //{
        //    _booksRepository = booksRepository;
        //}

        [HttpGet]
        public async Task<IActionResult> GetByIdAsync()
        {
            return Ok(await _unitOfWork.Books.GetByIdAsync(1));
        }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAllAsync()
        {
            return Ok(await _unitOfWork.Books.GetAllAsync());
        }

        [HttpGet("GetByName")]
        public IActionResult GetByName([FromQuery] string name)
        {
            var book = _unitOfWork.Books.Find(b => b.Author != null && b.Author.Name == name, new[] { "Author" });

            if (book == null || book.Author == null)
                return NotFound();

            var authorDto = new AuthorDto
            {
                Id = book.Author.Id,
                Name = book.Author.Name,
                Books = new List<BookDto>
                {
                    new BookDto
                    {
                        Id = book.Id,
                        Name = book.Title,
                        Image = book.CoverImageUrl ?? ""
                    }
                }
            };
            return Ok(authorDto);
        }

        [HttpGet("GetAllWithAuthors")]
        public async Task<IActionResult> GetAllWithAuthors([FromQuery] string name)
        {
            var books = (await _unitOfWork.Books.FindAllAsync(criteria: b => b.Author != null && b.Author.Name == name, includes: new[] { "Author" })).ToList();

            if (books == null || books.Count == 0)
                return NotFound();

            var author = books.First().Author;

            var authorDto = new AuthorDto
            {
                Id = author.Id,
                Name = author.Name,
                Books = books.Select(book => new BookDto
                {
                    Id = book.Id,
                    Name = book.Title,
                    Image = book.CoverImageUrl ?? ""
                }).ToList()
            };
            return Ok(authorDto);
        }

        [HttpGet("GetOrdered")]
        public async Task<IActionResult> GetOrdered()
        {
            var result = await _unitOfWork.Books.FindAllAsync(
                b => b.Title.Contains("New Book"),
                orderBy: b => b.Id,
                orderByDirection: OrderBy.Descending);

            return Ok(result);
        }

        [HttpPost("AddOne")]
        public async Task<IActionResult> AddAsync([FromBody] BookDto dto)
        {
            if (dto == null)
                return BadRequest();

            var book = new Book
            {
                AuthorId = dto.Id,
                Title = dto.Name,
                CoverImageUrl = dto.Image
            };

            var created = await _unitOfWork.Books.AddAsync(book);
            await _unitOfWork.CompleteAsync();
            return Ok(created);
        }

    }
}
