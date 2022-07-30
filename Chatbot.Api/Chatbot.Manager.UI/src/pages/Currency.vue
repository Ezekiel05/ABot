<template>
  <div>
    <div class="row">
      <div class="col-12">
        <card>
          <div class="row col-12">
            <div class="col-6">
              <h5 class="card-category">Currency Information</h5>
              <h2 class="card-title">Currency</h2>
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
        <v-card-text style="height: 200px; padding-top:5px;">
          <v-text-field
            label="Name"
            placeholder="Currency Name"
            outlined
            v-model="editedItem.name"
          ></v-text-field>
          <v-text-field
            label="Code"
            placeholder="Currency Code"
            outlined
            v-model="editedItem.code"
          ></v-text-field>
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
//import { cryptoTransApi } from '../router/cryptoTransApi';

export default {
  components: {
  },
  data() {
    return {
      dialogAdd: false,
      dialogDelete: false,
      toDeleteItem: {
        id: 0,
        name: "",
        code: "",
        created: "",
        modified: ""
      },
      table: {
        headers: [
          { text: 'ID', value: 'id' },
          { text: 'Name', value: 'name' },
          { text: 'Code', value: 'code' },
          { text: 'Created', value: 'createdDateString' },
          { text: 'Modified', value: 'modifiedDateString' },
          { text: 'Action', value: 'actions', sortable: false },
        ],
        values: []
      },
      editedIndex: -1,
      editedItem: {
        id: 0,
        name: "",
        code: "",
        created: "",
        modified: ""
      },
      defaultItem: {
        id: 0,
        name: "",
        code: "",
        created: "",
        modified: ""
      },
    }
  },
  computed: {
    dialogTitle() {
      return this.editedIndex === -1 ? "Add Currency" : 'Edit Currency';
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
    initialize() {
      // cryptoTransApi.Currency.GetAll().then((data) => {
      //   this.table.values = data;
      // });
    },

    save() {
      if (this.editedIndex > -1) {
        Object.assign(this.table.values[this.editedIndex], this.editedItem);
        this.editedItem.modified = moment(new Date()).utc().format("YYYY-MM-DD[T]HH:mm:ss[Z]");
        // cryptoTransApi.Currency.Update(this.editedItem).then(() =>
        // {
        //   this.initialize();
        //   this.close();
        // });
      } else {
        this.editedItem.created = moment(new Date()).utc().format("YYYY-MM-DD[T]HH:mm:ss[Z]");
        this.editedItem.modified = this.editedItem.created;
        console.log(this.editedItem);
        // cryptoTransApi.Currency.Add(this.editedItem).then(() =>
        // {
        //   this.initialize();
        //   this.close();
        // });
      }
    },

    editItem(item) {
      this.editedIndex = this.table.values.indexOf(item);
      this.editedItem = Object.assign({}, item);
      this.dialogAdd = true;
    },

    close() {
      this.dialogAdd = false;
      this.$nextTick(() => {
        this.editedItem = Object.assign({}, this.defaultItem);
        this.editedIndex = -1;
      });
    },

    deleteItem (item) {
      this.editedIndex = this.table.values.indexOf(item);
      this.editedItem = Object.assign({}, item);
      this.toDeleteItem = item;
      this.dialogDelete = true;
    },

    deleteItemConfirm () {
      // cryptoTransApi.Currency.Delete(this.toDeleteItem).then(() =>
      // {
      //   this.initialize();
      //   this.close();
      // });
      // this.closeDelete();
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
    this.initialize();
  }
}
</script>
