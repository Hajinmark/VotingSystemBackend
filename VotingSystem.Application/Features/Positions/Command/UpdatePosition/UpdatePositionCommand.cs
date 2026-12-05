using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using VotingSystem.Application.Utilities;

namespace VotingSystem.Application.Features.Positions.Command.NewFolder
{
    public class UpdatePositionCommand : IRequest<string>
    {
        public int PositionID { get; set; }
        public string PositionName { get; set; } = null!;
        public string ? Description { get; set; }
        public int DisplayOrder { get; set; }
        [JsonIgnore]
        public DateTime UpdatedAt { get; set; } = DateTime.Now;
    }
}
