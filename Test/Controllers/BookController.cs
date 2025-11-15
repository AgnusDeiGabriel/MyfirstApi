using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
[ApiController]
[Route("api/controller")]
public class BookControler : ControllerBase
{
    [HttpGet]
    public IActionResult GetBook()
    {
        return Ok(new string[]{"Bonjour Mr. Keno"});
    }
}

