// build rapid date input popup based on uib-datepicker-popup
app.directive('dateInputPopup', ['$compile',  function ($compile) {
    return {
        restrict: 'E',
        replace: true,
        scope: {
            model: "=",                 //  binding data 
            fontSize: "=",              //  font size
            location: "@",              //  = "navbar"
            containerId: "@",           //  ElementId of this popup
            dateFormat: "@",            //  Format date text 
            timeZone: "@",              //  Format date text as of the time zone
            enabled: "=",               //  Enable/Disable the entire widget
            show: "=",                  //  Visible/Hide the entire widget
            showButtonBar: "@",         //  Show Button Bar
            popupPlacement: "@",        //  popup placement of ui datepicker popup
            scrollToBottom: "@",        //  scroll browser page to bottom
            closeText: "@",             //  The text to display for the close button.
            clearText: "@",             //  The text to display for the clear button.
            currentText: "@",           //  The text to display for the current day button.
            allowNull: "@"              //  Allow to set date as null value (enable Clear button)

        },
        controller: ['$scope', function ($scope) {
            $scope.clickButton = function () {
                // open popup
                $scope.isPopupOpened = true;
                // reset back to day mode
                $scope.options = {
                    datepickerMode: "day"
                };

                if ($scope.scrollToBottom)
                   window.scrollTo(0, document.body.scrollHeight);
            }
            $scope.blur = function ($event) {
                // If dateInputPopup lost focus (blur), it should set focus on the first element at the container here.
                // This is to prevent the entire elements losing focus in the container.
                // As wj-popup will be closed from blur  (hideTrigger="blur"), this is a "trick" to prevent close due to dateInputPopup blur.
                //if ($scope.containerId != undefined) {
                //    var container = document.getElementById($scope.containerId);
                //    if (container != null) {
                //        var pageElems = container.querySelectorAll('input, select, textarea');
                //        if (pageElems.length > 0) {
                //            pageElems[0].focus();
                //        }
                //    }
                //}
               // console.log("k");
            }
          
        }],
        link: function (scope, element, attrs) {


         

            // By Default popup is closed
            scope.isPopupOpened = false;

            // By Default mode is 'day'
            scope.options = {
                datepickerMode: "day"
            };

            // Font Size
            var fontSize = "1em";
            if (scope.fontSize != undefined) {
                fontSize = scope.fontSize;
            }


            var template = "<div class=\"input-group dt-popup-group";

            if (scope.location != undefined) {
                if (scope.location === "navbar") {
                    template += " dt-popup-nav-group";
                }
            }

           


            template += "\" style=\"font-size:" + fontSize  + ";\" ";

            if (scope.show != undefined) {
                template += "ng-show=\"show\" ";            // use ng-show instead of ng-if; otherwise EDGE got issue.
            }

            template += " > ";
            template += "<input readonly ";
            template += "type=\"text\" ";
            template += "placeholder=\"" + scope.dateFormat +  "\" ";
            template += "class=\"dt-popup-txt\" ";
            template += "uib-datepicker-popup=\"" + scope.dateFormat + "\" ";
            template += "ng-model=\"model\"";

            if(scope.timeZone != undefined)
                template += "ng-model-options=\"{timezone: '" + scope.timeZone + "'}\" ";

            if(scope.showButtonBar != undefined)
                template += "show-button-bar=\"" + scope.showButtonBar + "\" ";

            if (scope.popupPlacement != undefined)
                template += "popup-placement=\"" +  scope.popupPlacement + "\" ";

            if (scope.closeText != undefined)
                template += "close-text=\"" +  scope.closeText +  "\" ";

            if (scope.clearText != undefined)
                template += "clear-text=\"" + scope.clearText + "\" ";

            if (scope.currentText != undefined)
                template += "current-text=\"" + scope.currentText + "\" ";

            if (scope.allowNull != undefined) {
                if (scope.allowNull == "false") {
                    template += "datepicker-popup-template-url=\"template/datepicker/popup_disable_clear_btn.html\" ";  // Customize
                }
            }
            


            template += "ng-blur=\"blur($event)\" ";
            template += "datepicker-options=\"options\" ";
            template += "is-open=\"isPopupOpened\" ";
            template += "ng-disabled=\"!enabled\" ";
            template += "/>";

            template += "<span class=\"input-group-btn\" style=\"width:0;\" >";
            template += "<button type=\"button\" ";
            template += "class=\"btn btn-xs dt-popup-btn\" ";
            template += "ng-click=\"clickButton()\" ";
            template += "ng-disabled=\"!enabled\"> "
            template += "<i class=\"glyphicon glyphicon-calendar\" style=\"font-size:" +  fontSize + ";\" ></i></button>";
            //template += "<i class=\"fa fa-calendar\" aria-hidden=\"true\" ></i></button>";
            template += "</span>";
            template += "</div>";
            var newElement = angular.element(template);
            $compile(newElement)(scope);
            element.replaceWith(newElement);
            
        
          
        }
    };
}]);


