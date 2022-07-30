<template>
  <div>
    <div class="row">
      <div class="col-12">
        <card>
          <div class="row col-12">
            <div class="col-6">
              <h5 class="card-category">Saved Chatbot conversations</h5>
              <h2 class="card-title">Messages</h2>
            </div>
            <div class="col-6">
              <v-btn
                color="primary"
                dark
                v-on:click="dialogAdd.show = true"
                style="float:right;"
              >
                + Add
              </v-btn>
            </div>
          </div>
          <div class="row col-6">
            <v-select
              class="col-6"
              ref="tokensDropdown"
              v-model="tokensDropdown.selected"
              :items="tokensDropdown.items"
              label="Search Token"
              outlined
              clearable
              required
            ></v-select>
            <div class="col-1"></div>
            <v-btn
              class="col-2"
              height="56px"
              color="primary"
              dark
              v-on:click="initializeTable"
            >
              Search
            </v-btn>
          </div>
          <v-data-table
            :options.sync="table_options"
            :headers="table.headers"
            :items="table.values"
            :items-per-page="10"
            :server-items-length="table.totalCount"
            :sort-by="['id']"
            :sort-desc="[true]"
            :loading="table.loading"
            :footer-props="{
              'items-per-page-options': [5, 10, 20, 50]
            }"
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
      v-model="dialogAdd.show"
      scrollable
      max-width="500px"
    >
      <v-card>
        <v-card-title>{{ dialogTitle }}</v-card-title>
        <v-divider></v-divider>
        <v-card-text style="padding-top:5px;">
          <v-form ref="form">
            <v-select
              ref="pricesDropdown"
              v-model="pricesDropdown.selected"
              :items="pricesDropdown.items"
              :rules="[() => !!pricesDropdown.selected || 'This field is required']"
              label="Price"
              outlined
              clearable
              required
            ></v-select>
            <v-select
              ref="transactionTypesDropdown"
              v-model="transactionTypesDropdown.selected"
              :items="transactionTypesDropdown.items"
              :rules="[() => !!transactionTypesDropdown.selected || 'This field is required']"
              label="Transaction Type"
              outlined
              clearable
              required
            ></v-select>
            <v-text-field
              label="Transaction Amount"
              outlined
              v-model="editedItem.transaction_Amount"
              type="number"
            ></v-text-field>
            <v-text-field
              label="Details"
              outlined
              v-model="editedItem.details"
            ></v-text-field>
          </v-form>
        </v-card-text>
        <v-divider></v-divider>
        <v-card-actions>
          <v-btn
            color="blue darken-1"
            text
            v-on:click="dialogAdd.show = false"
          >
            Cancel
          </v-btn>
          <v-btn
           :loading="dialogAdd.saveLoading"
           :disabled="this.pricesDropdown.selected == null || this.transactionTypesDropdown.selected == null"
            color="blue darken-1"
            text
            v-on:click="save()"
          >
            Save
          </v-btn>
        </v-card-actions>
      </v-card>
    </v-dialog>
    <v-dialog v-model="dialogDelete.show" max-width="500px">
      <v-card>
        <v-card-title class="text-h5">Are you sure you want to delete entry {{ toDeleteItem.id }}?</v-card-title>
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
//import { cryptoTransApi } from '../router/cryptoTransApi';

export default {
  components: {
  },
  data() {
    return {
      dialogAdd: {
        show: false,
        fieldsFilled: false,
        saveLoading: false
      },
      dialogDelete: {
        show: false,
        saveLoading: false
      },
      toDeleteItem: {
        id: 0,
        price_Id: 0,
        transaction_Type: 0,
        transaction_Amount: 0,
        details: "",
        created: "",
        modified: ""
      },
      table_options: {},
      table: {
        loading: false,
        totalCount: 0,
        headers: [
          { text: 'ID', value: 'id',  },
          { text: 'Conversion', value: 'token_To_Currency' },
          { text: 'Price Value', value: 'price_Value_String' },
          { text: 'Transaction Type', value: 'transaction_Type_Name' },
          { text: 'Transaction Amount', value: 'transaction_Amount_String' },
          { text: 'Converted Amount', value: 'converted_Amount_String' },
          { text: 'Details', value: 'details' },
          { text: 'Created', value: 'createdDateString' },
          { text: 'Modified', value: 'modifiedDateString' },
          { text: 'Action', value: 'actions', sortable: false },
        ],
        values: []
      },
      editedIndex: -1,
      editedItem: {
        id: 0,
        price_Id: 0,
        transaction_Type: 0,
        transaction_Amount: 0,
        details: "",
        created: "",
        modified: ""
      },
      defaultItem: {
        id: 0,
        price_Id: 0,
        transaction_Type: 0,
        transaction_Amount: 0,
        details: "",
        created: "",
        modified: ""
      },
      prices: [],
      pricesDropdown: {
        items: [],
        selected: null
      },
      transactionTypes: [],
      transactionTypesDropdown: {
        items: [],
        selected: null
      },
      tokens: [],
      tokensDropdown: {
        items: [],
        selected: null
      }
    }
  },
  computed: {
    dialogTitle () {
      return this.editedIndex === -1 ? "Add Transaction Log" : 'Edit Transaction Log';
    },
    dialogAdd_Show () {
      return this.dialogAdd.show;
    },
    dialogDelete_Show () {
      return this.dialogAdd.show;
    }
  },
  watch: {
    dialogAdd_Show (val) {
      val || this.close();
    },
    dialogDelete_Show (val) {
      val || this.closeDelete();
    },
    table_options: {
      handler () {
        this.initializeTable()
      },
      deep: true,
    },
  },
  mounted () {
    this.initializeTable()
  },
  methods: {
    initializePrices() {
      // cryptoTransApi.Price.GetAll().then((data) => {
      //   this.prices = data;
      //   data.forEach(price => {
      //     this.pricesDropdown.items.push(price.name);
      //   });
      //   this.initializeTransactionTypes();
      // });
    },

    initializeTransactionTypes() {
      // cryptoTransApi.TransactionLog.GetTransactionTypes().then((data) => {
      //   this.transactionTypes = data;
      //   data.forEach(transactionType => {
      //     this.transactionTypesDropdown.items.push(transactionType.name);
      //   });
      //   this.initializeTokens();
      //   this.initializeTable();
      // });
    },

    initializeTokens() {
      // cryptoTransApi.Token.GetAll().then((data) => {
      //   this.tokens = data;
      //   data.forEach(token => {
      //     this.tokensDropdown.items.push(token.code);
      //   });
      // });
    },

    initializeTable() {
      this.table.loading = true;
      this.table_options.token_Code = this.tokensDropdown.selected;
      // cryptoTransApi.TransactionLog.GetAllUsingPagination(this.table_options).then(data => {
      //   this.table.values = data.result;  
      //   this.table.totalCount = data.total;
      //   this.table.loading = false;
      // });
    },

    save() {
      this.dialogAdd.saveLoading = true;
      if (this.editedIndex > -1) {
        Object.assign(this.table.values[this.editedIndex], this.editedItem);
        this.editedItem.modified = moment(new Date()).utc().format("YYYY-MM-DD[T]HH:mm:ss[Z]");
        this.editedItem.price_Id = this.prices.find(price => price.name == this.pricesDropdown.selected)?.id;
        this.editedItem.transaction_Type = this.transactionTypes.find(transactionType => transactionType.name == this.transactionTypesDropdown.selected)?.id;
        this.editedItem.value = parseFloat(this.editedItem.value);
        // cryptoTransApi.TransactionLog.Update(this.editedItem).then(() =>
        // {
        //   this.initializeTable();
        //   this.close();
        // });
      } else {
        this.editedItem.created = moment(new Date()).utc().format("YYYY-MM-DD[T]HH:mm:ss[Z]");
        this.editedItem.modified = this.editedItem.created;
        this.editedItem.price_Id = this.prices.find(price => price.name == this.pricesDropdown.selected)?.id;
        this.editedItem.transaction_Type = this.transactionTypes.find(transactionType => transactionType.name == this.transactionTypesDropdown.selected)?.id;
        this.editedItem.value = parseFloat(this.editedItem.value);
        // cryptoTransApi.TransactionLog.Add(this.editedItem).then(() =>
        // {
        //   this.initializeTable();
        //   this.close();
        // });
      }
    },

    editItem(item) {
      this.editedIndex = this.table.values.indexOf(item);
      this.editedItem = Object.assign({}, item);
      this.pricesDropdown.selected = this.prices.find(price => price.id == this.editedItem.price_Id)?.name;
      this.transactionTypesDropdown.selected = this.transactionTypes.find(transactionType => transactionType.id == this.editedItem.transaction_Type)?.name;
      this.dialogAdd.show = true;
    },

    close() {
      this.dialogAdd.show = false;
      this.$nextTick(() => {
        this.editedItem = Object.assign({}, this.defaultItem);
        this.editedIndex = -1;
        this.pricesDropdown.selected = null;
        this.transactionTypesDropdown.selected = null;
        this.dialogAdd.saveLoading = false;
        this.$refs.form.reset();
      });
    },

    deleteItem (item) {
      this.editedIndex = this.table.values.indexOf(item);
      this.editedItem = Object.assign({}, item);
      this.toDeleteItem = item;
      this.dialogDelete.show = true;
    },

    deleteItemConfirm () {
      this.dialogDelete.saveLoading = true;
      // cryptoTransApi.TransactionLog.Delete(this.toDeleteItem).then(() =>
      // {
      //   this.initializeTable();
      //   this.close();
      // });
      this.closeDelete();
    },

    closeDelete () {
      this.dialogDelete.show = false;
      this.dialogDelete.saveLoading = false;
      this.toDeleteItem = this.defaultItem;
      this.$nextTick(() => {
        this.editedItem = Object.assign({}, this.defaultItem);
        this.editedIndex = -1;
      });
    },
  },
  created() {
    this.initializePrices();
  }
}
</script>
