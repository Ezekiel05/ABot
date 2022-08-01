import { apiConnect } from '../router/apiConnect'

const chatbotApiURL = "http://localhost/ChatbotApi";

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
    GetByPaginatedDateRange: (startDate, endDate, options) => {
      let endpoint = "/Message/";

      if (startDate && endDate) {
        let range = "(" + startDate + ')-(' + endDate + ")";
        return apiConnect.Post(chatbotApiURL + endpoint + range, options);
      }

      return apiConnect.Post(chatbotApiURL + endpoint + "paginated", options);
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
    GetAllPaginated: (options, intentId) => {
      let endpoint = "/Pattern/paginated";
      options.intentId = intentId;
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

    Response: {
      GetAll: () => {
        let endpoint = "/Response";
        return apiConnect.Get(chatbotApiURL + endpoint);
      },
      GetAllPaginated: (options, intentId) => {
        let endpoint = "/Response/paginated";
        options.intentId = intentId;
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
      GetAllPaginated: (options, intentId) => {
        let endpoint = "/Response/content/paginated";
        options.intentId = intentId;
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
    }
  },
};

export { chatbotApi };