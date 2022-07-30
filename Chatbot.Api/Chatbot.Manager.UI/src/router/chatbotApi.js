import { apiConnect } from '../router/apiConnect'

const chatbotApiURL = "http://localhost/ChatbotApi";

const chatbotApi = {
  Chatbot: {
    Restart: () => {
      let endpoint = "/Restart";
      return apiConnect.Get(chatbotApiURL + endpoint);
    },
    Initialize: () => {
      let endpoint = "/Initialize";
      return apiConnect.Get(chatbotApiURL + endpoint);
    },
    Reset: () => {
      let endpoint = "/Reset";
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
};

export { chatbotApi };