using Chatbot.Api.DTO;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Chatbot.Service
{
    public class IntentAndResponseService : IIntentAndResponseService
    {
        private readonly IIntentService _intentService;
        private readonly IResponseService _responseService;
        private readonly IPatternService _patternService;

        public IntentAndResponseService
        (
            IIntentService intentService,
            IResponseService responseService,
            IPatternService patternService
        )
        {
            _intentService = intentService;
            _responseService = responseService;
            _patternService = patternService;
        }

        public async Task<IList<Intent>> GetAll()
        {
            IList<Model.Intent> intents = await _intentService.GetAll();
            IList<Model.Response> responses = await _responseService.GetAll();
            IList<Model.ResponseContent> responseContents = await _responseService.GetAllContents();
            IList<Model.Pattern> patterns = await _patternService.GetAll();

            IList<Intent> intentsWithResponses = new List<Intent>();

            foreach (Model.Intent intent in intents)
            {
                Intent intentToAdd = new Intent
                {
                    Tag = intent.Tag,
                    UniqueId = intent.Guid,
                    Patterns = patterns.Where(pattern => pattern.IntentId == intent.Id).Select(pattern => pattern.Text).ToList(),
                    Responses = responses.Where(resp => resp.IntentId == intent.Id)
                                         .Select(resp => new Response
                                         {
                                             IsQuestion = resp.IsQuestion,
                                             Responses = responseContents.Where(cont => cont.ResponseId == resp.Id && !string.IsNullOrEmpty(cont.ResponseText))
                                                            .OrderBy(cont => cont.OrderIndex)
                                                            .Select(cont => cont.ResponseText)
                                                            .ToList()
                                         })
                                         .Where(r => r.Responses.Count > 0)
                                         .ToList()
                };

                if (intentToAdd.Responses.Count > 0)
                {
                    intentsWithResponses.Add(intentToAdd);
                }
            }

            return intentsWithResponses;
        }

        public async Task<bool> BulkSave(IList<Intent> intents)
        {
            if (intents.Count <= 0)
            {
                return false;
            }

            intents.ToList().ForEach(intent =>
            {
                Model.Intent savedIntent = new Model.Intent { Tag = intent.Tag };
                Task.Run(async() => savedIntent = await _intentService.Save(savedIntent)).Wait();

                intent.Patterns.ToList().ForEach(pattern =>
                {
                    Model.Pattern savedPattern = new Model.Pattern
                    {
                        IntentId = savedIntent.Id,
                        Text = pattern
                    };

                    Task.Run(async () => savedPattern = await _patternService.Save(savedPattern)).Wait();
                });

                intent.Responses.ToList().ForEach(response =>
                {
                    Model.Response savedResponse = new Model.Response
                    {
                        IntentId = savedIntent.Id,
                        IsQuestion = response.IsQuestion
                    };

                    Task.Run(async () => savedResponse = await _responseService.Save(savedResponse)).Wait();

                    for (int i = 0; i < response.Responses.Count; i++)
                    {
                        Model.ResponseContent savedContent = new Model.ResponseContent
                        {
                            OrderIndex = i + 1,
                            ResponseId = savedResponse.Id,
                            ResponseText = response.Responses[i]
                        };

                        Task.Run(async () => savedContent = await _responseService.SaveContent(savedContent)).Wait();
                    }
                });
            });

            return true;
        }
    }
}
