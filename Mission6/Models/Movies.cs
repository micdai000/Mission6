using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Mission6.Models;

public class Movies
{
    [Key]
    [Required]
    public int MovieID { get; set; }
    [ForeignKey("CategoryId")]
    public int CategoryId { get; set; }
    public Category Category { get; set; }
    [Required]
    public string Title { get; set; }
    [Required]
    [Range(1888, int.MaxValue, ErrorMessage = "Year must be 1888 or later.")]
    public int Year { get; set; }
    [Required]
    public string Director  { get; set; }
    [Required]
    public string Rating { get; set; }
    public bool? Edited  { get; set; }
    public string? lentTo { get; set; }
    [Required]
    public bool CopiedToPlex  { get; set; }
    [StringLength(25)]
    public string? Notes { get; set; }

}