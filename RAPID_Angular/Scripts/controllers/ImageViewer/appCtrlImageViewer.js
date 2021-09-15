// add controller to app module

'use strict';

// get reference to app module
var app = angular.module('app', ['ngSanitize']);

app.controller('appCtrlImageViewer', [ '$scope', '$window', 
    function ( $scope, $window) {

        $scope.viewer = null;

        // Resize Canvas
        angular.element($window).bind('resize', function () {
            $scope.setCanvasSize();
        });

        $scope.isResettingDraw = false;

        $scope.setCanvasSize = function () {
            var canvas = document.getElementById('canvas');

            // Set Height and Width
            if (canvas) {
                
                var height = $(window).height();
                var width = $(window).width();

                width = width * 0.95;

                if (height > 100.0)
                    height = height - 75.0;

                canvas.width = width;
                canvas.height = height;

                //console.log(width);
                //console.log(height);

                // Reset Image Draw
                if (!$scope.isResettingDraw) {
                    setTimeout(function () {
                        $scope.initDraw();
                        $scope.isResettingDraw = false;
                    }, 250);
                }
              
                $scope.isResettingDraw = true;
               
            }

        };

        $scope.startup = function () {

            $scope.setCanvasSize();

            var canvas = document.getElementById('canvas');
            var img = document.getElementById("img");
            $scope.viewer = new Viewer(canvas, img);
                 setTimeout(function () {
                     $scope.initDraw();
                }, 250);
        };


        $scope.zoomIn = function () {
            if ($scope.viewer) {
                $scope.viewer.scale(1.25);
            }
        };

        $scope.zoomOut = function () {
            if ($scope.viewer) {
                $scope.viewer.scale(0.75);
            }
        };

        $scope.originalSize = function () {
            if ($scope.viewer) {
                $scope.viewer.setOriginalSize();
            }
        };


        $scope.hRevert = function () {
            if ($scope.viewer) {
                $scope.viewer.hRevert();
            }
        };


        $scope.vRevert = function () {
            if ($scope.viewer) {
                $scope.viewer.vRevert();
            }
        };

        $scope.rotateRight = function () {
            if ($scope.viewer) {
                $scope.viewer.rotate(Math.PI / 4);
            }
        };

        $scope.rotateLeft = function () {
            if ($scope.viewer) {
                $scope.viewer.rotate(-Math.PI / 4);
            }
        };

        $scope.initDraw = function () {
            if ($scope.viewer) {
                $scope.viewer.init();
                $scope.viewer.draw();
            }
        };



        //-------------------------------------------------------------------------------
        $scope.startup();

    }]);

