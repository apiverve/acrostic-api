using System;
using System.Collections.Generic;
using System.Text;
using Newtonsoft.Json;

namespace APIVerve.API.AcrosticPuzzleGenerator
{
    /// <summary>
    /// Query options for the Acrostic Puzzle Generator API
    /// </summary>
    public class AcrosticPuzzleGeneratorQueryOptions
    {
        /// <summary>
        /// The keyword or phrase to spell out, letters A-Z (3-15 letters recommended, max 100); spaces, hyphens and apostrophes between words are dropped, so love you spells LOVEYOU
        /// </summary>
        [JsonProperty("word")]
        public string Word { get; set; }

        /// <summary>
        /// Theme: random, positive, nature, adventure, friendship, learning (any other value is rejected)
        /// </summary>
        [JsonProperty("theme")]
        public string Theme { get; set; }

        /// <summary>
        /// Set to true to generate a downloadable puzzle image
        /// </summary>
        [JsonProperty("image")]
        public bool? Image { get; set; }
    }
}
