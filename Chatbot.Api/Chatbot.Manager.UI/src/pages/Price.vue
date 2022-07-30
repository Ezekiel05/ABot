<template>
  <div>
    <div class="row">
      <div class="col-12">
        <card>
          <div class="row col-12">
            <div class="col-6">
              <h5 class="card-category">Price Information</h5>
              <h2 class="card-title">Price</h2>
            </div>
            <div class="col-6">
              <v-btn
                color="primary"
                dark
                v-on:click="dialogAdd = true"
                style="float:right;"
              >
                + Add
              </v-btn>
            </div>
          </div>
          <v-data-table
            :headers="table.headers"
            :items="table.values"
            :items-per-page="5"
            class="elevation-1"
          >
            <template v-slot:[`item.actions`]="{ item }">
              <v-icon
                small
                class="mr-2"
                @click="editItem(item)"
              >
                mdi-pencil
              </v-icon>
              <v-icon
                small
                @click="deleteItem(item)"
              >
                mdi-delete
              </v-icon>
            </template>
          </v-data-table>
        </card>
      </div>
    </div>
    <v-dialog
      v-model="dialogAdd"
      scrollable
      max-width="500px"
    >
      <v-card>
        <v-card-title>{{ dialogTitle }}</v-card-title>
        <v-divider></v-divider>
        <v-card-text style="padding-top:5px;">
          <v-form ref="form">
            <v-autocomplete
              v-model="tokensDropdown.selected"
              :items="tokensDropdown.items"
              :rules="[() => !!tokensDropdown.selected || 'This field is required']"
              label="Token"
              outlined
              clearable
              required
            ></v-autocomplete>
            <v-autocomplete
              v-model="currenciesDropdown.selected"
              :items="currenciesDropdown.items"
              :rules="[() => !!currenciesDropdown.selected || 'This field is required']"
              label="Currency"
              outlined
              clearable
              required
            ></v-autocomplete>
            <v-text-field
              label="Price Value"
              placeholder="Price of token based on selected currency"
              outlined
              v-model="editedItem.value"
              type="number"
            ></v-text-field>
          </v-form>
        </v-card-text>
        <v-divider></v-divider>
        <v-card-actions>
          <v-btn
            color="blue darken-1"
            text
            v-on:click="dialogAdd = false"
          >
            Cancel
          </v-btn>
          <v-btn
            color="blue darken-1"
            text
            v-on:click="save()"
          >
            Save
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
    <v-dialog v-model="dialogDelete" max-width="500px">
      <v-card>
        <v-card-title class="text-h5">Are you sure you want to delete {{ toDeleteItem.name }}?</v-card-title>
        <v-card-actions>
          <v-spacer></v-spacer>
          <v-btn color="blue darken-1" text @click="closeDelete">Cancel</v-btn>
          <v-btn color="blue darken-1" text @click="deleteItemConfirm">OK</v-btn>
          <v-spacer></v-spacer>
        </v-card-actions>
      </v-card>
    </v-dialog>
  </div>
</template>

<script>
import moment from 'moment';
// import { cryptoTransApi } from '../router/cryptoTransApi';

export default {
  components: {
  },
  data() {
    return {
      dialogAdd: false,
      dialogDelete: false,
      toDeleteItem: {
        id: 0,
        token_Id: 0,
        currency_Id: 0,
        value: 0,
        created: "",
        modified: ""
      },
      table: {
        headers: [
          { text: 'ID', value: 'id' },
          { text: 'Token', value: 'token_Info' },
          { text: 'Currency', value: 'currency_Info' },
          { text: 'Price', value: 'value_String' },
          { text: 'Created', value: 'createdDateString' },
          { text: 'Modified', value: 'modifiedDateString' },
          { text: 'Action', value: 'actions', sortable: false },
        ],
        values: []
      },
      editedIndex: -1,
      editedItem: {
        id: 0,
        token_Id: 0,
        currency_Id: 0,
        value: 0,
        created: "",
        modified: ""
      },
      defaultItem: {
        id: 0,
        token_Id: 0,
        currency_Id: 0,
        value: 0,
        created: "",
        modified: ""
      },
      tokens: [],
      tokensDropdown: {
        items: [],
        selected: ""
      },
      currencies: [],
      currenciesDropdown: {
        items: [],
        selected: ""
      }
    }
  },
  computed: {
    dialogTitle() {
      return this.editedIndex === -1 ? "Add Price" : 'Edit Price';
    },
  },
  watch: {
    dialogAdd (val) {
      val || this.close();
    },
    dialogDelete (val) {
      val || this.closeDelete();
    },
  },
  methods: {
    initializeTokens() {
      // cryptoTransApi.Token.GetAll().then((data) => {
      //   this.tokens = data;
      //   data.forEach(token => {
      //     this.tokensDropdown.items.push(token.name);
      //   });
      //   this.initializeCurrencies();
      // });
    },

    initializeCurrencies() {
      // cryptoTransApi.Currency.GetAll().then((data) => {
      //   this.currencies = data;
      //   data.forEach(currency => {
      //     this.currenciesDropdown.items.push(currency.name);
      //   });
      //   this.initializeTable();
      // });
    },

    initializeTable() {
      // cryptoTransApi.Price.GetAll().then((data) => {
      //   this.table.values = data;
      // });
    },

    save() {
      if (this.editedIndex > -1) {
        Object.assign(this.table.values[this.editedIndex], this.editedItem);
        this.editedItem.modified = moment(new Date()).utc().format("YYYY-MM-DD[T]HH:mm:ss[Z]");
        this.editedItem.token_Id = this.tokens.find(token => token.name == this.tokensDropdown.selected)?.id;
        this.editedItem.currency_Id = this.currencies.find(currency => currency.name == this.currenciesDropdown.selected)?.id;
        this.editedItem.value = parseFloat(this.editedItem.value);
        // cryptoTransApi.Price.Update(this.editedItem).then(() =>
        // {
        //   this.initializeTable();
        //   this.close();
        // });
      } else {
        this.editedItem.created = moment(new Date()).utc().format("YYYY-MM-DD[T]HH:mm:ss[Z]");
        this.editedItem.modified = this.editedItem.created;
        this.editedItem.token_Id = this.tokens.find(token => token.name == this.tokensDropdown.selected)?.id;
        this.editedItem.currency_Id = this.currencies.find(currency => currency.name == this.currenciesDropdown.selected)?.id;
        this.editedItem.value = parseFloat(this.editedItem.value);
        // cryptoTransApi.Price.Add(this.editedItem).then(() =>
        // {
        //   this.initializeTable();
        //   this.close();
        // });
      }
    },

    editItem(item) {
      this.editedIndex = this.table.values.indexOf(item);
      this.editedItem = Object.assign({}, item);
      this.tokensDropdown.selected = this.tokens.find(token => token.id == this.editedItem.token_Id)?.name;
      this.currenciesDropdown.selected = this.currencies.find(currency => currency.id == this.editedItem.currency_Id)?.name;
      this.dialogAdd = true;
    },

    close() {
      this.dialogAdd = false;
      this.$nextTick(() => {
        this.editedItem = Object.assign({}, this.defaultItem);
        this.editedIndex = -1;
        this.tokensDropdown.selected = "";
        this.currenciesDropdown.selected = "";
        this.$refs.form.reset();
      });
    },

    deleteItem (item) {
      this.editedIndex = this.table.values.indexOf(item);
      this.editedItem = Object.assign({}, item);
      this.toDeleteItem = item;
      this.dialogDelete = true;
    },

    deleteItemConfirm () {
      // cryptoTransApi.Price.Delete(this.toDeleteItem).then(() =>
      // {
      //   this.initializeTable();
      //   this.close();
      // });
      this.closeDelete();
    },

    closeDelete () {
      this.dialogDelete = false;
      this.toDeleteItem = this.defaultItem;
      this.$nextTick(() => {
        this.editedItem = Object.assign({}, this.defaultItem);
        this.editedIndex = -1;
      });
    },
  },
  created() {
    this.initializeTokens();
  }
}
</script>
