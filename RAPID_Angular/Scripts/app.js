var app = angular.module('app', ['wj']);


app.filter("mydate", function () {
    var re = /\/Date\(([0-9]*)\)\//;
    return function (x) {
        var m = x.match(re);
        if (m) return new Date(parseInt(m[1]));
        else return null;
    };
});

//app.controller('appCtrl', function appCtrl($scope) {
////    // value to bind to
////    //$scope.someValue = 3.5;


////    //$scope.showConfirm = function () {
////    //    // Appending dialog to document.body to cover sidenav in docs app
////    //    $scope.someValue = 1;
////    //};

////    //$scope.showConfirm = function (x) {
////    //    $scope.$broadcast("showConfirm", { a: x });
//    //};

//});


function parseDateJ(input) {
    var dateString = input.substr(6);
    var currentTime = new Date(parseInt(dateString));
    var month = currentTime.getMonth() + 1;
    var day = currentTime.getDate();
    var year = currentTime.getFullYear();
    return month + "/" + day + "/" + year;
}

function parseDateJForTimestamp(input) {
    var dateString = input.substr(6);
    var currentTime = new Date(parseInt(dateString));
    var month = currentTime.getMonth() + 1;
    var day = currentTime.getDate();
    var year = currentTime.getFullYear();
    var h = addZero(currentTime.getHours());
    var m = addZero(currentTime.getMinutes());
    var s = addZero(currentTime.getSeconds());
    return month + "/" + day + "/" + year + ' ' + h + ':' + m + ':' + s;
}
function addZero(i) {
    if (i < 10) {
        i = "0" + i;
    }
    return i;
}