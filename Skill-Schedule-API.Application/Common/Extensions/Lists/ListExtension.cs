using System.Text;

namespace Skill_Schedule_API.Application.Common.Extensions.Lists;

internal static class ListExtension
{

    extension(List<string> values)
    {
        public string ReduceToOne()
        {
            StringBuilder mensagens = new();
            values.ForEach(value =>
            {
                _ = mensagens.AppendLine(value);
            });

            return mensagens.ToString();
        }
    }
}
