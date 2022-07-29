const axios = require('axios');


const apiConnect = {
  Get: (url) => {
    const promise = axios.get(url);
    const dataPromise = promise
      .then((response) => response.data)
      .catch((error) => console.log(error));
    return dataPromise;
  },

  Post: (url, data) => {
    const promise = axios({
      method: "post",
      url: url,
      headers: {
        'content-type': 'application/json'
      },
      data: data
    });
    const dataPromise = promise
      .then((response) => response.data)
      .catch((error) => console.log(error));
    return dataPromise;
  },

  Patch: (url, data) => {
    const promise = axios({
      method: "patch",
      url: url,
      headers: {
        'content-type': 'application/json'
      },
      data: data
    });
    const dataPromise = promise
      .then((response) => response.data)
      .catch((error) => console.log(error));
    return dataPromise;
  },

  Delete: (url, data) => {
    const promise = axios.delete(url, { data: data });
    const dataPromise = promise
      .then((response) => response.data)
      .catch((error) => console.log(error));
    return dataPromise;
  }
};

export { apiConnect };