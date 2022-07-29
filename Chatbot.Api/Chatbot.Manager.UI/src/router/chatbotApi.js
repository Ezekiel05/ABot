import { apiConnect } from '../router/apiConnect'

const chatbotApiURL = "http://localhost/Chatbot";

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