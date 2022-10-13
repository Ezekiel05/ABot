import { apiConnect } from '../router/apiConnect'

//const chatbotApiURL = "http://localhost:5649"; //Debug
const chatbotApiURL = "http://localhost/chatbotapi"; //"Local Deploy
//const chatbotApiURL = "https://aspnetclusters-84691-0.cloudclusters.net"; //Prod

const chatbotApi = {
  Chatbot: {
    Restart: () => {
      let endpoint = "/Chatbot/Restart";
      return apiConnect.Get(chatbotApiURL + endpoint);
    },
    Initialize: () => {
      let endpoint = "/Chatbot/Initialize";
      return apiConnect.Get(chatbotApiURL + endpoint);
    },
    Reset: () => {
      let endpoint = "/Chatbot/Reset";
      return apiConnect.Get(chatbotApiURL + endpoint);
    }
  },

  Message: {
    GetAll: () => {
      let endpoint = "/Message";
      return apiConnect.Get(chatbotApiURL + endpoint);
    },
    GetByPaginated: (options) => {
      let endpoint = "/Message/paginated";

      return apiConnect.Post(chatbotApiURL + endpoint, options);
    }
  },

  Intent: {
    GetAll: () => {
      let endpoint = "/Intent";
      return apiConnect.Get(chatbotApiURL + endpoint);
    },
    GetAllPaginated: (options) => {
      let endpoint = "/Intent/paginated";
      return apiConnect.Post(chatbotApiURL + endpoint, options);
    },
    GetById: (id) => {
      let endpoint = "/Intent/";
      return apiConnect.Get(chatbotApiURL + endpoint + id);
    },
    Save: (intent) => {
      let endpoint = "/Intent";
      return apiConnect.Post(chatbotApiURL + endpoint, intent);
    },
    Delete: (id) => {
      let endpoint = "/Intent/";
      return apiConnect.Delete(chatbotApiURL + endpoint + id);
    }
  },

  Pattern: {
    GetAll: () => {
      let endpoint = "/Pattern";
      return apiConnect.Get(chatbotApiURL + endpoint);
    },
    GetAllPaginated: (options) => {
      let endpoint = "/Pattern/paginated";
      return apiConnect.Post(chatbotApiURL + endpoint, options);
    },
    GetById: (id) => {
      let endpoint = "/Pattern/";
      return apiConnect.Get(chatbotApiURL + endpoint + id);
    },
    Save: (pattern) => {
      let endpoint = "/Pattern";
      return apiConnect.Post(chatbotApiURL + endpoint, pattern);
    },
    Delete: (id) => {
      let endpoint = "/Pattern/";
      return apiConnect.Delete(chatbotApiURL + endpoint + id);
    },
  },
  Response: {
    GetAll: () => {
      let endpoint = "/Response";
      return apiConnect.Get(chatbotApiURL + endpoint);
    },
    GetAllPaginated: (options) => {
      let endpoint = "/Response/paginated";
      return apiConnect.Post(chatbotApiURL + endpoint, options);
    },
    GetById: (id) => {
      let endpoint = "/Response/";
      return apiConnect.Get(chatbotApiURL + endpoint + id);
    },
    Save: (response) => {
      let endpoint = "/Response";
      return apiConnect.Post(chatbotApiURL + endpoint, response);
    },
    Delete: (id) => {
      let endpoint = "/Response/";
      return apiConnect.Delete(chatbotApiURL + endpoint + id);
    }
  },

  ResponseContent: {
    GetAll: () => {
      let endpoint = "/Response/content";
      return apiConnect.Get(chatbotApiURL + endpoint);
    },
    GetAllPaginated: (options) => {
      let endpoint = "/Response/content/paginated";
      return apiConnect.Post(chatbotApiURL + endpoint, options);
    },
    GetById: (id) => {
      let endpoint = "/Response/content/";
      return apiConnect.Get(chatbotApiURL + endpoint + id);
    },
    Save: (response) => {
      let endpoint = "/Response/content";
      return apiConnect.Post(chatbotApiURL + endpoint, response);
    },
    Delete: (id) => {
      let endpoint = "/Response/content/";
      return apiConnect.Delete(chatbotApiURL + endpoint + id);
    }
  },

  Feedback: {
    GetAll: () => {
      let endpoint = "/Feedback";
      return apiConnect.Get(chatbotApiURL + endpoint);
    },
    GetByPaginated: (options) => {
      let endpoint = "/Feedback/paginated";

      return apiConnect.Post(chatbotApiURL + endpoint, options);
    }
  }
};

export { chatbotApi };