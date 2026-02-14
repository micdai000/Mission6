using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Mission6.Models;

public class Movies
{
    [Key]
    [Required]
    public int MovieID { get; set; }
    [Required]
    public string Category { get; set; }
    [Required]
    public string Title { get; set; }
    [Required]
    public string Year { get; set; }
    [Required]
    public string Director  { get; set; }
    [Required]
    public string Rating { get; set; }
    public bool? Edited  { get; set; }
    public string? lentTo { get; set; }
    [StringLength(25)]
    public string? Notes { get; set; }

}