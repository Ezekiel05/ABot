<template>
    <div>
      <div class="row">
        <div class="col-12">
          <v-card>
            <div class="row col-12">
              <div class="col-6">
                <v-card-title>
                  Feedback
                </v-card-title>
              </div>
            </div>
            <div class="row col-10">
              <v-card-title>
                <v-menu
                  v-model="dateRangePicker"
                  :close-on-content-click="false"
                  max-width="290"
                  offset-y
                >
                  <template v-slot:activator="{ on, attrs }">
                    <v-text-field
                      v-model="dateRangeText"
                      label="Date range"
                      prepend-icon="mdi-calendar"
                      readonly
                      v-bind="attrs"
                      v-on="on"
                    ></v-text-field>
                  </template>
                  <v-date-picker
                    v-model="table_options.dates"
                    @change="dateRangePicker = false"
                    range
                  ></v-date-picker>
                </v-menu>
                <v-col cols="6">
                  <v-select
                    prepend-icon="mdi-message"
                    label="Feedback Score"
                    v-model="feedback_select"
                    :items="feedback_select_items"
                    item-text="state"
                    return-object
                  ></v-select>
                </v-col>
              </v-card-title>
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
              :options.sync="pagination_options"
              :headers="table.headers"
              :items="table.values"
              :items-per-page="10"
              :server-items-length="table.totalCount"
              :loading="table.loading"
              :footer-props="{
                'items-per-page-options': [5, 10, 20, 50]
              }"
              class="elevation-1"
            >
            </v-data-table>
          </v-card>
        </div>
      </div>
    </div>
  </template>
  
  <script>
  import moment from 'moment';
  import { chatbotApi } from '../router/chatbotApi';
  
  export default {
    components: {
    },
    data() {
      return {
        dateRangePicker: false,
        table_options: {
          dates: [],
          startDate: "",
          endDate: ""
        },
        feedback_select: { state: 'All', value: null },
        feedback_select_items: [
          { state: 'All', value: null },
          { state: '5', value: 5 },
          { state: '4', value: 4 },
          { state: '3', value: 3 },
          { state: '2', value: 2 },
          { state: '1', value: 1 }
        ],
        pagination_options: {
          itemsPerPage: 10,
          sortBy: ["id"],
          sortDesc: [false]
        },
        table: {
          loading: false,
          totalCount: 0,
          headers: [
            { text: 'ID', value: 'id',  },
            { text: 'Session Info Id', value: 'sessionInfoId' },
            { text: 'Chat Message', value: 'chatMessage' },
            { text: 'From Bot', value: 'isBot' },
            { text: 'Message Date', value: 'messageDateString' }
          ],
          values: []
        }
      }
    },
    watch: {
      pagination_options: {
        handler () {
          this.initializeTable()
        },
        deep: true,
      },
    },
    computed: {
      dateRangeText() {
        let dateCount = this.table_options.dates.length;
        if (dateCount < 1) {
          return "";
        }
  
        let start = this.table_options.dates[0];
  
        if (dateCount < 2) {
          this.table_options.startDate = start;
          this.table_options.endDate = start;
          return this.table_options.startDate + ' - ' + this.table_options.endDate;
        }
  
        let end = this.table_options.dates[1];
  
        if (start < end) {
          this.table_options.startDate = start;
          this.table_options.endDate = end;
        } else {
          this.table_options.startDate = end;
          this.table_options.endDate = start;
        }
  
        return this.table_options.startDate + ' to ' + this.table_options.endDate;
      }
    },
    created() {
      let dateNow = moment(new Date()).format("yyyy-MM-DD");
      this.table_options.dates.push(dateNow);
      this.table_options.dates.push(dateNow);
      this.initializeTable();
    },
    methods: {
      initializeTable() {
        this.table.loading = true;
        this.pagination_options.startDate = this.table_options.startDate;
        this.pagination_options.endDate = this.table_options.endDate;
        this.pagination_options.showBotMessages = this.from_select.value;
  
        chatbotApi.Message.GetByPaginated(
          this.pagination_options
        ).then(data => {
          if (data === undefined) {
            return;
          }
          this.table.values = data.result;  
          this.table.totalCount = data.total;
          this.table.loading = false;
        });
      }
    }
  }
  </script>
  