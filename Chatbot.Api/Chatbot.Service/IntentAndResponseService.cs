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
                    Responses = responses.Where(resp => resp.IntentId == intent.Id)
                                         .Select(resp => 
                                            responseContents.Where(cont => cont.ResponseId == resp.Id)
                                                            .OrderBy(cont => cont.OrderIndex)
                                                            .Select(cont => cont.ResponseText)
                                                            .ToList()
                                         )
                                         .ToList(),
                    Patterns = patterns.Where(pattern => pattern.IntentId == intent.Id).Select(pattern => pattern.Text).ToList()
                };

                intentsWithResponses.Add(intentToAdd);
            }

            return intentsWithResponses;
        }

        public async Task<bool> BulkSave(IList<Intent> intents)
        {
            throw new System.NotImplementedException();
        }
    }
}
