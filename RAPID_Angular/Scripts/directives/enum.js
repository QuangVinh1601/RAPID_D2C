var app = angular.module('app');
app.constant('_enum', {
    CRUD: {
        Read: 0,
        Create: 1,
        Update: 2,
        Delete: 3,
        Copy: 4             // Add Copy Mode
    },
    byte: {
        KB: 1024,
        MB: 1048576         // 1024 * 1024
    },
    cxtMenuHeader: {
        seperator: "<div class=\"wj-state-disabled\" style=\"width:100%;height:1px;background-color:lightgray\"></div>",
        enable_item: "<div><span>{0}</span><div>",
        disable_item: "<div class=\"wj-state-disabled\"><span>{0}</span></div>"
    }

});