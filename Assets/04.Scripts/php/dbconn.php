<?php
    $mysql_host = "localhost";
    $mysql_user  = "wjst4321";
    $mysql_password = "tkdgus12!@";
    $mysql_db = "wjst4321";

    $con = mysqli_connect($mysql_host, $mysql_user, $mysql_password, $mysql_db);
// DB 연결 시도
    if(!$con)
        die("Could not Connect".mysqli_connect_error());

        session_start();
// DB 연결 완료
?>