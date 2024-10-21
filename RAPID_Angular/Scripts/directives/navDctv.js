

// build navigation menu with menu, submenu, separator
app.directive('navMenu', [ '$compile', function ($compile) {
    return {
        restrict: 'E',
        replace: true,
        scope: {
            val: '=',
            click: '&'
        },
        controller: ['$scope', function ($scope) {
            $scope.clickAction = function (action) {
                $scope.click({action: action});
            }
        }],
        link: function (scope, element, attrs) {
            if (scope.val.type == "sm" && scope.val.children !== undefined && scope.val.children.length > 0) {
               // console.log('sm: ' + scope.val.display);
                template = '<li class="dropdown dropdown-submenu"> ' +
                           '  <a  class="dropdown-toggle" data-toggle="dropdown" href="#">{{val.display}}</a> ' +
                           '  <ul class="dropdown-menu"> ' +
                           '     <nav-menu ng-repeat="item in val.children" val="item" ></nav-menu> ' +
                           '  </ul> ' +
                           '</li> ';
            }
            else if (scope.val.type == "m") {
                if (!scope.val.click) {
                    //template = '<li><a href="{{val.href}}"  >{{val.display}}</a></i> ';
                    template = '<li><a href="{{val.href}}" ng-click="clickAction(\'' + scope.val.href + '\')">{{val.display}}</a></i> ';        // 2.0.3.0 (2018-11-16)
                }
                else {
                    template = '<li><a href="#" ng-click="clickAction(\'' + scope.val.click + '\')">{{val.display}}</a></i> ';
                }
            }
            else if (scope.val.type == "s") {
              //  console.log('s');
                template = '<li class="divider"></li> ';
            }

            var newElement = angular.element(template);
         //   console.log(newElement);
            $compile(newElement)(scope);
            element.replaceWith(newElement);
            
        }
    };
}]);

// Use Shared Scope
app.directive('navTab', ['$compile', function ($compile) {
    return {
        restrict: 'AE',
        terminal: true,
        link: function (scope, element, attrs) {

            // href
            //var href = (scope.x.isMaster) ? scope.x.id : scope.x.order;
            // 1.9.1.0 (2018-4-13)
            var hef = "";
            if (scope.x.isMaster) {
                href = scope.x.id;
            } else {
                href = (scope.x.formName) ? scope.x.formName + '_' + scope.x.order + '_' + scope.x.id : scope.x.order + '_' + scope.x.id;
            }



            // li id
            var li_id = (scope.x.isMaster) ? 'li_' + scope.x.id : scope.x.id;

            // Element HTML 
            if (scope.x.order == 1) {
                template = '<li id="' + li_id + '" class="nav-item" ';
                if (scope.x.liNgShowFunc) {
                    template += 'ng-show="' + scope.x.liNgShowFunc + '" ';
                }
                template += ' > ';

                template += '<a id="a_' + scope.x.id + '" href="#' + href + '" class="active" ';
                if (scope.x.aNgClassFunc) {
                    template += 'ng-class="' + scope.x.aNgClassFunc + '" ';
                }


                template += 'data-bs-toggle="tab" ';

                //if (scope.x.isMaster)
                template += 'ng-click="onClickTab(\'' + scope.x.id + '\')" >';       // 1.9.1.0 (2018-4-13)

                // 2.2.4.0 (2023-01-12)
                template += '<span';
                if (scope.x.spanNgBindFunc) {
                    template += ' ng-bind="' + scope.x.spanNgBindFunc + '" ';
                }
                template += '>' + scope.x.name + '</span></a> ';
                template += '</li> ';

                //template += '<span id="s_' + scope.x.id + '" >' + scope.x.name + '</span></a> ';        // 2.2.4.0 (2023-01-12)
                //template += '</li> ';
            } else {

                template = '<li id="' + li_id + '" class="nav-item" ';
                if (scope.x.liNgShowFunc) {
                    template += 'ng-show="' + scope.x.liNgShowFunc + '" ';
                }
                template += ' > ';

                template += '<a id="a_' + scope.x.id + '" href="#' + href + '" ';
                if (scope.x.aNgClassFunc) {
                    template += 'ng-class="' + scope.x.aNgClassFunc + '" ';
                }
                
                template += 'data-bs-toggle="tab" ng-click="onClickTab(\'' + scope.x.id + '\')">';         

                // 2.2.4.0 (2023-01-12)
                template += '<span';
                if (scope.x.spanNgBindFunc) {
                    template += ' ng-bind="' + scope.x.spanNgBindFunc + '" ';
                }
                template += '>' + scope.x.name + '</span></a> ';       
                template += '</li> ';
            }

            var newElement = angular.element(template);
            $compile(newElement)(scope);
            element.replaceWith(newElement);

        }
    };
}]);

// Use Shared Scope
app.directive('navPane', ['$compile', function ($compile) {
    return {
        restrict: 'E',
        replace: true,
        link: function (scope, element, attrs) {

            // id
            //var id = (scope.x.isMaster) ? scope.x.id : scope.x.order;
            // 1.9.1.0 (2018-4-13)
            var id = "";
            if (scope.x.isMaster) {
                id = scope.x.id;
            } else {
                id = (scope.x.formName) ? scope.x.formName + '_' + scope.x.order + '_' + scope.x.id : scope.x.order + '_' + scope.x.id;
            }



            if (scope.x.order == 1) {
                template = '<div class="tab-pane active" id="' + id + '"> ' +
                            '<ng-include src="\''+  scope.x.pane + '\'"></ng-include> ' +
                            '</div> '
            } else {
                template =  '<div class="tab-pane" id="' + id + '">' +
                    '    <ng-include src="\'' + scope.x.pane + '\'"></ng-include>' +
                    '</div> ';
            }
            var newElement = angular.element(template);
            $compile(newElement)(scope);
            element.replaceWith(newElement);

        }
    };
}]);


app.directive('optionsClass', [ '$parse', function ($parse) {
    return {
        require: 'select',
        link: function (scope, elem, attrs, ngSelect) {
            // get the source for the items array that populates the select.
            var optionsArray = attrs.ngOptions.split(' ');
            var optionsSourceStr = optionsArray.pop();

            //Get the field name that represents the label of the option (the item before 'for')
            var labelField = '';
            angular.forEach(optionsArray, function (token, index) {
                if (token == "for") {
                    var itemParts = optionsArray[index - 1].split('.');
                    labelField = (itemParts.length == 2) ? itemParts[1] : optionsArray[index - 1];
                    return;
                    //return false;
                }
            });

            // use $parse to get a function from the options-class attribute
            // that you can use to evaluate later.
            getOptionsClass = $parse(attrs.optionsClass);
            scope.$watchCollection(optionsSourceStr, function (items) {
                scope.$$postDigest(function () {
                    // when the options source changes loop through its items.
                    angular.forEach(items, function (item, index) {
                        // evaluate against the item to get a mapping object for
                        // for your classes.
                        var classes = getOptionsClass(item),
                        // also get the option you're going to need. This can be found
                        // by looking for the option with the appropriate index in the
                        // value attribute.
                        option = elem.find("option[label='" + item[labelField] + "']");
                        // now loop through the key/value pairs in the mapping object
                        // and apply the classes that evaluated to be truthy.
                        angular.forEach(classes, function (add, className) {
                            if (add) {
                                angular.element(option).addClass(className);
                            }
                        });
                    });
                });
            });
        }
    };
}]);


//app.directive('ngElementReady', [function () {
//    return {
//        priority: Number.MIN_SAFE_INTEGER, // execute last, after all other directives if any.
//        restrict: "A",
//        link: function ($scope, $element, $attributes) {
//            $scope.$eval($attributes.ngElementReady); // execute the expression in the attribute.
//        }
//    };
//}]);

app.directive('ngElementReady', function ($parse) {
    return {
        restrict: 'A',
        link: function ($scope, elem, attrs) {
            elem.ready(function () {
                $scope.$apply(function () {
                    var func = $parse(attrs.ngElementReady);
                    func($scope);
                })
            })
        }
    }
});


// context menu directive
app.directive('ctxMenu', function () {

    return {
        restrict: 'A',
        link: function (scope, element, attrs) {

            // get context menu and drop-down list
            var host = document.getElementById(attrs.ctxMenu),
                menu = wijmo.Control.getControl(host),
                dropDown = menu._dropDown;

            //// update from row attrs into menu.itemSource
            //if (menu != undefined && attrs.row != undefined) {
            //    if (menu._lbx._items != undefined) {
            //        var items = menu._lbx._items;
            //        var row = attrs.row;
            //        angular.forEach(items, function (data) {
            //                data.row = row;
            //        });
            //    }
            //}



            // show the drop-down list in response to the contextmenu command
            element[0].addEventListener('click', function (e) {
                e.preventDefault();
                menu.selectedIndex = -1;
                showPopup(dropDown, e);
                dropDown.focus();
            });
            dropDown.addEventListener('blur', function() {
                setTimeout(function() {
                    dropDown.style.visibility = 'hidden';
                }, 100);
            }, true);
        }
    }

    function showPopup(popup, ref) {

       

        // make sure popup is a child of the body
        var p = popup.parentElement;
        if (p && p != document.body) {
            p.removeChild(popup);
            p = null;
        }
        if (!p) {
            document.body.appendChild(popup)
        }

        // calculate popup position
        wijmo.setCss(popup, {
            visibility: 'hidden',
            display: ''
        });

  

        var sz = popup.getBoundingClientRect(),
            left =0,
            top = 0;

        // Get Click on element parent which is flexgrid RowHeader
        var rowHeader = ref.target.parentElement;
        if (rowHeader != undefined) {
            var sz1 = rowHeader.getBoundingClientRect();
            left = sz1.right;
            top = sz1.top;
        } else {
            left = ref.clientX - sz.width / 2;
            top = ref.clientY - sz.height / 2
        }


        // make sure popup is visible
        left = Math.max(0, Math.min(left, innerWidth - sz.width));
        top = Math.max(0, Math.min(top, innerHeight - sz.height));

        // show the popup
        wijmo.setCss(popup, {
            position: 'absolute',
            left: left + pageXOffset,
            top: top + pageYOffset,
            visibility: 'visible',
            display: ''
        });
    }
});


app.directive('shownBsCollapse',  [ '$parse', function ($parse) {
    return {
        restrict: 'A',
        link: function (scope, elem, attr, ctrl) {
            var collapse = "#" + attr.id;
            $(collapse).on('shown.bs.collapse', function (e) {
                var scopeExpression = attr.shownBsCollapse;
                var invoker = $parse(scopeExpression);
                scope.$apply(function () {
                    invoker(scope, {$event : e});
                });
            });
        }
    };
}]);

app.directive('loading', function () {
    return {
        restrict: 'E',
        replace: true,
        template: '<div class="loading"><img src="~/images/loader.gif" width="20" height="20" />LOADING...</div>',
        link: function (scope, element, attr) {
            scope.$watch('loading', function (val) {
                if (val)
                    $(element).show();
                else
                    $(element).hide();
            });
        }
    }
});


// 2.0.7.0 (2019-6-19)  integer-only positive
app.directive('integerOnly', function () {
    return {
        require: 'ngModel',
        link: function (scope, element, attrs, modelCtrl) {

            modelCtrl.$parsers.push(function (inputValue) {
                var transformedInput = inputValue ? inputValue.replace(/[^\d]/g, '') : null;

                if (transformedInput != inputValue) {
                    modelCtrl.$setViewValue(transformedInput);
                    modelCtrl.$render();
                }

                return transformedInput;
            });
        }
    }; 
});
    

app.directive('numericOnly', function () {
    return {
        require: 'ngModel',
        link: function (scope, element, attrs, modelCtrl) {

            modelCtrl.$parsers.push(function (inputValue) {
                var transformedInput = inputValue ? inputValue.replace(/[^\d.-]/g, '') : null;

                if (transformedInput != inputValue) {
                    modelCtrl.$setViewValue(transformedInput);
                    modelCtrl.$render();
                }

                return transformedInput;
            });
        }
    }; 
});
    
// 1.9.7.0 (2018-7-27)  text input add autocomplete="off"
app.directive('numberSpin', function () {
    
    return {
        restrict: 'E',
        scope: {
            "ngModel": '=',
            "step": '=?',
            "max": '=?',
            "min": '=?',
            "ngDisabled": '=?',
        },
        template:
        '<div>' +
        '<input numeric-only  data-ng-blur="changecontrol()" autocomplete="off"  data-ng-model="ngModel" data-ng-disabled="ngDisabled" ng-pattern="onlyNumbers" type="text">' +
        '<a class="ns-plus"  data-ng-click="plus()" a-disabled="ngDisabled" >+</a>' +
        '<a class="ns-minus" data-ng-click="minus()" a-disabled="ngDisabled" >-</a> </div>',
      
       

        // '<div   class="input-group number-spin-group" > ' +
        //'<span class=\"input-group-btn\" style=\"width:0;\" ><button  class="btn btn-xs" ng-click="minus()"  type="button">-</button></span>' +
        //'<input class="number-spin-input" numeric-only  ng-blur="changecontrol()"  ng-model="ngModel" ng-disabled="ngDisabled" ng-pattern="onlyNumbers" type="text">' +
        //'<span class=\"input-group-btn\" style=\"width:0;\" ><button  class="btn btn-xs" ng-click="plus()" type="button">+</button></span>' +
        //'</div>',

        link: function (scope, elem, attrs) {
            if (angular.isUndefined(scope.ngModel))
            {

                scope.ngModel = 0;

            }
            if (angular.isUndefined(scope.step)) {

                scope.step = 1;

            }
            if (angular.isUndefined(scope.max) ) {

                scope.max = 999;

            }
            if (angular.isUndefined(scope.min) ) {

                scope.min = 0;

            }
            
            scope.onlyNumbers = /^-?\d+$/;

            scope.plus = function () {
                if (scope.ngDisabled == false) {
                    var value = parseInt(scope.ngModel);
                    if (value + scope.step <= scope.max) {
                        scope.ngModel = value + scope.step;
                    }
                }
            }

            scope.minus = function () {
                if (scope.ngDisabled == false) {
                    var value = parseInt(scope.ngModel);
                    if (value - scope.step >= scope.min) {
                        scope.ngModel = value - scope.step;
                    }
                }
            }
             
            scope.changecontrol = function () {
                if (scope.ngModel < scope.min) {
                    scope.ngModel = scope.min;
                }
                else if (scope.ngModel > scope.max) {
                    scope.ngModel = scope.max;
                }


            }
             
        }
    }
});


app.directive('caseInsensitiveOptions',['_service', function (_service) {
    return {
        restrict: 'A',
        require: ['ngModel', 'select'],
        link: function (scope, el, attrs, ctrls) {
            var ngModel = ctrls[0];
            ngModel.$formatters.push(function (value) {
                if (value) {
                    var option = [].filter.call(el.children(), function (option) {
                        return option.value.toLowerCase() === value.toLowerCase()
                    })[0]; //find option using case insensitive search.

                    return option ? option.value : value;
                } else {
                    return value;
                }
               
            });
        }
    }
}]);


// Required to ng-options;
// Reference: https://docs.angularjs.org/api/ng/directive/select
// If the viewValue of ngModel does not match any of the options, 
// then the control will automatically add an "unknown" option, 
// for example <option value="?" selected="selected"></option>
// which it then removes when the mismatch is resolved.
//
// Actually, For SFU module, value from model may be out of lov list and then the directive is to 
// update value and innerHTML of "unknown" option as $viewValue and update css text color for this option.
app.directive('sfuSelectHandler', function () {
    return {
        require: "^ngModel",
        link: function (scope, elem, attrs, ngModel) {
            // Update Element when data source of ng-options changes
            //if (attrs.sfuSelectHandler) {
            //    scope.$watch(attrs.sfuSelectHandler, function () {
            //        scope.$evalAsync(function () {
            //            updateElements(scope, elem, attrs, ngModel);
            //        });
            //    });
            //}

            // Update Element when ng-model changes
            scope.$watch(attrs.ngModel, function() {
                scope.$evalAsync(function () {
                    updateElements(scope, elem, attrs, ngModel);
                });
            });

            // Common Function
            function updateElements(scope, elem, attrs, ngModel) {
                // ----------------------------------------------------------
                // Compare $viewValue with lov case insensitive
                var matched = false;
                if (ngModel.$viewValue) {
                    angular.forEach(elem.find('option'), function (o, k) {
                        if (ngModel.$viewValue.toLowerCase() === o.innerText.toLowerCase()) {
                            matched = true;
                        }
                    });
                } else if (isNullOrWhitespace(ngModel.$viewValue)) {    // 1.9.3.0 (2018-5-16)
                    matched = true;
                }

                // -----------------------------------------------------------
                // Options
                angular.forEach(elem.find('option'), function (o, k) {

                    if (o.value == '?') {
                        o.id = "not-in-list";
                        o.value = ngModel.$viewValue ? ngModel.$viewValue : "";
                        o.innerHTML = ngModel.$viewValue ? ngModel.$viewValue : "";

                        if (matched) {
                            angular.element(o).removeClass('option-not-in-list');
                            angular.element(o).addClass('option-in-list');
                        } else {
                            angular.element(o).removeClass('option-in-list');
                            angular.element(o).addClass('option-not-in-list');
                        }

                    } else {
                        angular.element(o).removeClass('option-not-in-list');
                        if (o.disabled) {                                     // 2.1.3.0 (2021-5-14)
                            angular.element(o).addClass('disable-option-in-list');
                        } else {
                            angular.element(o).addClass('option-in-list');
                        }
                    }
                });

                // ------------------------------------------------------------
                // Select
                if (elem) {
                    var slt = elem[0];
                    if (slt) {

                        // Check selected option whenever id = 'not-in-list'
                        var isfound = false;
                        var opt = slt.options[slt.selectedIndex];
                        if (opt) {
                            if (opt.id == 'not-in-list' && !matched) {
                                isfound = true;
                            }
                        }
                        // Change Text Colour
                        if (isfound) {
                            elem.removeClass("option-in-list");
                            elem.addClass("option-not-in-list");
                        } else {
                            elem.removeClass("option-not-in-list");
                            elem.addClass("option-in-list");
                        }
                    }
                }

            };

            // 1.9.3.0 (2018-5-16)
            function isNullOrWhitespace(input) {
                if (typeof input !== 'string') return true;
                if (typeof input === 'undefined' || input == null) return true;
                return input.replace(/\s/g, '').length < 1;
            };
        }
    }
});


// 2.0.2.0 (2018-10-11)  sfu-selectl-handle not use filter and include record value in lov.
app.directive('sfuSelectHandlerF', ['$parse', function ($parse) {
    return {
        require: "^ngModel",
       
        link: function (scope, elem, attrs, ngModel) {
           

            // Update Element when ng-model changes
            scope.$watch(attrs.ngModel, function () {
                scope.$evalAsync(function () {
                    updateElements(scope, elem, attrs, ngModel);
                });
            });

            // Common Function
            function updateElements(scope, elem, attrs, ngModel) {
                if (ngModel.$viewValue) {

                    // Loading LOV
                    var lov = scope.$eval(attrs.sfuSelectHandlerF);
                    if (lov) {

                        // -----------------------------------------------------------
                        // Options
                        angular.forEach(elem.find('option'), function (o, k) {
                            if (o.innerText) {
                                var nm = lov.filter(function (x) {
                                    return (x.value == o.innerText && x.nm == true);
                                });
                                if (nm.length > 0) {
                                    angular.element(o).removeClass('option-in-list');
                                    angular.element(o).addClass('option-not-in-list');
                                } else {
                                    angular.element(o).removeClass('option-not-in-list');
                                    if (o.disabled) {                                     // 2.1.3.0 (2021-5-14)
                                        angular.element(o).addClass('disable-option-in-list');
                                    } else {
                                        angular.element(o).addClass('option-in-list');
                                    }
                                }
                            }
                        });

                        // ------------------------------------------------------------
                        // Select
                        if (elem) {
                            var slt = elem[0];
                            if (slt) {

                                var opt = slt.options[slt.selectedIndex];
                                if (opt) {
                                    if (opt.innerText) {
                                        var nm = lov.filter(function (x) {
                                            return (x.value == opt.innerText && x.nm == true);
                                        });
                                        if (nm.length > 0) {
                                            elem.removeClass("option-in-list");
                                            elem.addClass("option-not-in-list");
                                        } else {
                                            elem.removeClass("option-not-in-list");
                                            elem.addClass("option-in-list");
                                        }
                                    }
                                }
                            }
                        }

                    }

                }
            };


        }
    }
}]);

app.directive('ofsSelectHandler', function () {
    return {
        require: "^ngModel",
        link: function (scope, elem, attrs, ngModel) {

            // Update Element when data source of ng-options changes
            if (attrs.ofsSelectHandler) {
                scope.$watch(attrs.ofsSelectHandler, function () {
                    scope.$evalAsync(function () {
                        updateElements(scope, elem, attrs);
                        // updateElements(scope, elem, attrs, ngModel);
                    });
                });
            }

            // Update Element when ng-model changes
            scope.$watch(attrs.ngModel, function () {
                scope.$evalAsync(function () {
                    updateElements(scope, elem, attrs);
                });
            });

            // Common Function
            function updateElements(scope, elem, attrs) {
                //// -----------------------------------------------------------
                //// Options
                //angular.forEach(elem.find('option'), function (o, k) {
                //    if (o.id == 'epay_default') {
                //        angular.element(o).removeClass('black-text');
                //        angular.element(o).addClass('blue-text');
                //    } else {
                //        angular.element(o).removeClass('blue-text');
                //        angular.element(o).addClass('black-text');
                //    }
                //});


                // ------------------------------------------------------------
                // Select
                if (elem) {
                    var slt = elem[0];
                    if (slt) {
                        // Change Text Colour
                        var opt = slt.options[slt.selectedIndex];
                        if (opt) {
                            if (opt.id == 'epay_default') {
                                elem.removeClass("black-text");
                                elem.addClass("blue-text");
                            } else {
                                elem.removeClass("blue-text");
                                elem.addClass("black-text");
                            }
                        }
                    }
                }
            };


        }
    }
});


// e.g. select-place-holder="please select report to generate|lov_report"
app.directive('selectPlaceHolder', function () {
    return {
        //require: "^ngModel",
        link: function (scope, elem, attrs) {
           
            var placeholder = "";       // default empty placeholder


            if (attrs.selectPlaceHolder) {
                var parameters = attrs.selectPlaceHolder.split('|');
                if (parameters.length > 0) {

                    // Placeholder values
                    placeholder = parameters[0];

                    // Update Element when data source of ng-options changes
                    if (parameters.length > 1) {
                        var lov = parameters[1].trim();
                        if (lov) {
                            scope.$watch(lov, function () {
                                scope.$evalAsync(function () {
                                    updateElements(scope, elem, attrs);
                                });
                            });
                        }
                    }
                }

            }

                  
            // Update Element when ng-model changes
            scope.$watch(attrs.ngModel, function () {
                scope.$evalAsync(function () {
                    updateElements(scope, elem, attrs);
                });
            });

            // Common Function
            function updateElements(scope, elem, attrs) {
                // -----------------------------------------------------------
                // Options
                angular.forEach(elem.find('option'), function (o, k) {
                    if (o.value == '?') {
                        o.id = "place-holder";
                        o.innerHTML = placeholder; 
                        angular.element(o).removeClass('option-in-list');
                        angular.element(o).addClass('option-place-holder');
                    } else {
                        angular.element(o).removeClass('option-place-holder');
                        if (o.disabled) {                                     // 2.1.3.0 (2021-5-14)
                            angular.element(o).addClass('disable-option-in-list');
                        } else {
                            angular.element(o).addClass('option-in-list');
                        }
                    }
                });


                // ------------------------------------------------------------
                // Select
                if (elem) {
                    var slt = elem[0];
                    if (slt) {
                        // Change Text Colour
                        var opt = slt.options[slt.selectedIndex];
                        if (opt) {
                            if (opt.id == 'place-holder') {
                                elem.removeClass("option-in-list");
                                elem.addClass("option-place-holder");
                            } else {
                                elem.removeClass("option-place-holder");
                                elem.addClass("option-in-list");
                            }
                        }
                    }
                }
            };

        }
    }
});






//app.directive('stringToNumber', function() {
//    return {
//        require: 'ngModel',
//        link: function(scope, element, attrs, ngModel) {
//            ngModel.$parsers.push(function(value) {
//                return '' + value;
//            });
//            ngModel.$formatters.push(function(value) {
//                return parseFloat(value);
//            });
//        }
//    };
//});

//// for Input type=file
//app.directive("filesInput", function() {
//    return {
//        require: "ngModel",
//        link: function postLink(scope,elem,attrs,ngModel) {
//            elem.on("change", function(e) {
//                var files = elem[0].files;
//                ngModel.$setViewValue(files);
//            })
//        }
//    }
//});


app.directive('aDisabled', function () {
    return {
        compile: function (tElement, tAttrs, transclude) {
            //Disable ngClick
            tAttrs["ngClick"] = "!(" + tAttrs["aDisabled"] + ") && (" + tAttrs["ngClick"] + ")";

            //return a link function
            return function (scope, iElement, iAttrs) {

                //Toggle "disabled" to class when aDisabled becomes true
                scope.$watch(iAttrs["aDisabled"], function (newValue) {
                    if (newValue !== undefined) {
                        iElement.toggleClass("disabled", newValue);
                    }
                });

                //Disable href on click
                iElement.on("click", function (e) {
                    if (scope.$eval(iAttrs["aDisabled"])) {
                        e.preventDefault();
                    }
                });
            };
        }
    };
});