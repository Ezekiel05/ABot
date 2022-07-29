import { apiConnect } from '../router/apiConnect'

const cryptoTransApiURL = "http://localhost:6872/";//"https://localhost:44308/";

const cryptoTransApi = {
  Token: {
    GetAll: () => {
      let endpoint = "Tokens/";
      return apiConnect.Get(cryptoTransApiURL + endpoint);
    },

    GetById: (id) => {
      let endpoint = "Token/" + id;
      return apiConnect.Get(cryptoTransApiURL + endpoint);
    },

    Add: (token) => {
      let endpoint = "Token/"
      return apiConnect.Post(cryptoTransApiURL + endpoint, token);
    },

    Update: (token) => {
      let endpoint = "Token/"
      return apiConnect.Patch(cryptoTransApiURL + endpoint, token);
    },

    Delete: (token) => {
      let endpoint = "Token/"
      return apiConnect.Delete(cryptoTransApiURL + endpoint, token);
    }
  },

  Currency: {
    GetAll: () => {
      let endpoint = "Currencies/";
      return apiConnect.Get(cryptoTransApiURL + endpoint);
    },

    GetById: (id) => {
      let endpoint = "Currency/" + id;
      return apiConnect.Get(cryptoTransApiURL + endpoint);
    },

    Add: (currency) => {
      let endpoint = "Currency/"
      return apiConnect.Post(cryptoTransApiURL + endpoint, currency);
    },

    Update: (currency) => {
      let endpoint = "Currency/"
      return apiConnect.Patch(cryptoTransApiURL + endpoint, currency);
    },

    Delete: (currency) => {
      let endpoint = "Currency/"
      return apiConnect.Delete(cryptoTransApiURL + endpoint, currency);
    }
  },

  Price: {
    GetAll: () => {
      let endpoint = "Prices/";
      return apiConnect.Get(cryptoTransApiURL + endpoint);
    },

    GetById: (id) => {
      let endpoint = "Price/" + id;
      return apiConnect.Get(cryptoTransApiURL + endpoint);
    },

    Add: (price) => {
      let endpoint = "Price/"
      return apiConnect.Post(cryptoTransApiURL + endpoint, price);
    },

    Update: (price) => {
      let endpoint = "Price/"
      return apiConnect.Patch(cryptoTransApiURL + endpoint, price);
    },

    Delete: (price) => {
      let endpoint = "Price/"
      return apiConnect.Delete(cryptoTransApiURL + endpoint, price);
    }
  },

  TransactionLog: {
    GetAll: () => {
      let endpoint = "TransactionLogs/";
      return apiConnect.Get(cryptoTransApiURL + endpoint);
    },

    GetAllUsingPagination: (options) => {
      let endpoint = "TransactionLogs/";
      return apiConnect.Post(cryptoTransApiURL + endpoint, options);
    },

    GetById: (id) => {
      let endpoint = "TransactionLog/" + id;
      return apiConnect.Get(cryptoTransApiURL + endpoint);
    },

    GetTransactionTypes: () => {
      let endpoint = "TransactionLog/GetTransactionTypes/";
      return apiConnect.Get(cryptoTransApiURL + endpoint);
    },

    Add: (price) => {
      let endpoint = "TransactionLog/"
      return apiConnect.Post(cryptoTransApiURL + endpoint, price);
    },

    Update: (price) => {
      let endpoint = "TransactionLog/"
      return apiConnect.Patch(cryptoTransApiURL + endpoint, price);
    },

    Delete: (price) => {
      let endpoint = "TransactionLog/"
      return apiConnect.Delete(cryptoTransApiURL + endpoint, price);
    }
  }
};

export { cryptoTransApi };