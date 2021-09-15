
app.directive('uibTimepickerTimezone', [function () {
    return {
        restrict: 'A',
        priority: 1,
        require: 'ngModel',
        link: function (scope, element, attr, ctrl) {

            var offset = 0.0;
            if (attr.uibTimepickerTimezone != undefined) {
                var localTimeZone = new Date().toString().match(/([-\+][0-9]+)\s/)[1];
                var serverTimeZone = attr.uibTimepickerTimezone.replace(":", "");
                if (localTimeZone !== serverTimeZone) {
                    var localOffset = Number(localTimeZone.substring(0, 3)) + ((localTimeZone.substring(3, 5) == "30") ? 0.5 : 0.0);
                    var serverOffset = Number(serverTimeZone.substring(0, 3)) + ((serverTimeZone.substring(3, 5) == "30") ? 0.5 : 0.0);
                    offset = (serverOffset - localOffset) * 60;
                }
            }

            ctrl.$formatters.push(function (value) {
                var date = value;
                if (value) {
                    date = new Date(Date.parse(value));
                    date = new Date(date.getTime() + (60000 * offset));
                }
                return date;
            });

            ctrl.$parsers.push(function (value) {
                var date = value;
                if (value) {
                    var date = new Date(value.getTime() - (60000 * offset));
                }
                return date;
            });
        }
    };
}]);

app.directive("timeOnlyFormat", ['$filter', function ($filter) {
    return {
        restrict: 'A',
        require: 'ngModel',
        scope: {
            showMeridian: '=',
        },
        link: function (scope, element, attrs, ngModel) {
            var parseTime = function (viewValue) {

                if (!viewValue) {
                    ngModel.$setValidity('time', true);
                    return null;
                } else if (angular.isDate(viewValue) && !isNaN(viewValue)) {
                    ngModel.$setValidity('time', true);
                    return viewValue;
                } else if (angular.isString(viewValue)) {
                    var timeRegex = /^(0?[0-9]|1[0-2]):[0-5][0-9] ?[a|p]m$/i;
                    if (!scope.showMeridian) {
                        timeRegex = /^([01]?[0-9]|2[0-3]):[0-5][0-9]$/;
                    }
                    if (!timeRegex.test(viewValue)) {
                        ngModel.$setValidity('time', false);
                        return undefined;
                    } else {
                        ngModel.$setValidity('time', true);
                        var date = new Date();
                        var sp = viewValue.split(":");
                        var apm = sp[1].match(/[a|p]m/i);
                        if (apm) {
                            sp[1] = sp[1].replace(/[a|p]m/i, '');
                            if (apm[0].toLowerCase() == 'pm') {
                                sp[0] = sp[0] + 12;
                            }
                        }
                        date.setHours(sp[0], sp[1]);
                        return date;
                    };
                } else {
                    ngModel.$setValidity('time', false);
                    return undefined;
                };
            };

            ngModel.$parsers.push(parseTime);

            var showTime = function (data) {
                parseTime(data);
                var timeFormat = (!scope.showMeridian) ? "HH:mm" : "hh:mm a";
                return $filter('date')(data, timeFormat);
            };
            ngModel.$formatters.push(showTime);
            scope.$watch('showMeridian', function (value) {
                var myTime = ngModel.$modelValue;
                if (myTime) {
                    element.val(showTime(myTime));
                }

            });
        }
    };
}]);

//app.directive('timeInputPopup', ['$compile', function ($compile) {
//    return {
//        restrict: 'E',
//        replace: true,
//        scope: {
//            id: "@",                    //  Id
//            model: "=",                 //  binding data 
//            timeZone: "@",              //  Format date text as of the time zone
//            enabled: "=",               //  Enable/Disable the entire widget
//            show: "=",                  //  Visible/Hide the entire widget
//            hourStep: "@",              //  Hour Step
//            minuteStep: "@",            //  Minute Step
//            showMeridian: "@",          //  Show Meridian
//            closeText: "@"              //  The text to display for the close button.
//        },
//        controller: ['$scope', function ($scope) {
//            $scope.clickButton = function () {
//                if ($scope.time_popup) {
//                    if ($scope.time_popup.isVisible) {
//                        $scope.time_popup.hide();
//                    } else {
//                        $scope.time_popup.show(false);
//                    }
//                }
//            }
//            $scope.changed = function () {
//    //            console.log($scope.model);
//            };
//        }],
//        link: function (scope, element, attrs) {


//            scope.time_popup = null;
//            var template = "";

//            //var template = "<div> ";
//            //template += "<div class=\"input-group\" style=\"width:100px\"> ";
//            //template +=  "<input id=\"" + scope.id + "\" ";
//            //template +=  "class=\"form-control2\" ";
//            //template +=  "readonly ";
//            //template +=  "time-only-format ";
//            //template +=  "show-meridian=\"" + scope.showMeridian + "\" ";
//            //template +=  "uib-timepicker-timezone=\"" + scope.timeZone + "\" ";
//            //template +=  "ng-model=\"model\" ";
//            //template +=  "ng-disabled=\"!enabled\" /> ";
//            //template +=  "<span class=\"input-group-btn\"> ";
//            //template +=  "<button class=\"btn btn-xs\" ";
//            //template +=  "type=\"button\" ";
//            //template +=  "ng-disabled=\"!enabled\" ";
//            //template +=  "ng-click=\"clickButton()\"> ";
//            //template +=  "<i class=\"glyphicon glyphicon-time\"></i> ";
//            //template +=  "</button> ";
//            //template +=  "</span> ";
//            //template +=  "</div> ";

//            //template +=  "<wj-popup show-trigger=\"None\" ";
//            //template +=  "owner=\"#" + scope.id + "\" ";
//            //template +=  "control=\"time_popup\" ";
//            //template +=  "hide-trigger=\"None\" ";
//            //template +=  "fade-in=\"false\" ";
//            //template +=  "fade-out=\"false\"> ";
//            //template +=  "<div class=\"popover-content\"> ";

//            //template += "<div uib-timepicker ";
//            //template +=  "class=\"time-picker\" ";
//            //template +=  "uib-timepicker-timezone=\"" + scope.timeZone + "\" ";
//            //template +=  "ng-model=\"model\" ";
//            //template +=  "ng-change=\"changed()\" ";
//            //template +=  "hour-step=\"" + scope.hourStep + "\" ";
//            //template +=  "minute-step=\"" + scope.minuteStep + "\" ";
//            //template +=  "show-meridian=\"" + scope.showMeridian + "\"> ";
//            //template += "</div> ";

//            //template +=  "<div><hr style=\"margin:5px 0px\" /></div> ";
//            //template +=  "<div> ";
//            //template +=  "<button type=\"button\" ";
//            //template +=  "class=\"btn btn-sm btn-success pull-right uib-close\" ";
//            //template +=  "ng-click=\"clickButton()\" ";
//            //template +=  "style=\"padding:3px 6px;margin-bottom:5px;\">" + scope.closeText + "</button> ";
//            //template +=  "</div> ";
//            //template +=  "</div> ";
//            //template +=  "</wj-popup> ";
//            //template += "</div> ";

//            //var newElement = angular.element(template);
//            //$compile(newElement)(scope);
//            //element.replaceWith(newElement);

//        }
//    };
//}]);