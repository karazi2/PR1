using RefactoringExample.Models;
using RefactoringExample.Services;

namespace RefactoringExample.Handlers
{
    public class RequestRouter
    {
        private readonly IRequestProcessor processor;
        private readonly IApiHandler apiHandler;
        private readonly IPageHandler pageHandler;

        public RequestRouter(IRequestProcessor processor, IApiHandler api, IPageHandler page)
        {
            this.processor = processor;
            apiHandler = api;
            pageHandler = page;
        }

        public void Route(Request request)
        {
            var value = processor.Extract(request);
            var result = processor.Process(value);

            if (processor.IsApi(request))
                apiHandler.Handle(value, result);
            else
                pageHandler.Handle(value, result);
        }
    }
}
