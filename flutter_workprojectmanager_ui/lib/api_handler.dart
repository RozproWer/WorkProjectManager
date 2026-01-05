import 'dart:convert';
import 'dart:io';
import 'package:flutter_workprojectmanager_ui/model.dart';
import 'package:http/http.dart' as http;
// import 'package:http/io_client.dart';

class ApiHandler {
  late String baseUri = "";
  final String uriMobile = "https://localhost:5001/api/users";
  final String uriDesktop = "https://localhost:5001/api/users";

  Future<List<User>> getUserData() async{
    List<User> data = [];

    User notConnected = User(userId: -1, name: "NotConnected", address: "NotConnected");
    List<User> dummy = [];
    dummy.add(notConnected);

    if(Platform.isAndroid || Platform.isIOS){
      baseUri = uriMobile;
    }
    else if(Platform.isWindows){
      baseUri = uriDesktop;
    }

    final uri = Uri.parse(baseUri); 
    try {
      // final ioc = HttpClient();
      // ioc.badCertificateCallback = (X509Certificate cert, String host, int port) => true;
      // final http = IOClient(ioc);


      final response = await http.get(
        uri,
        headers: <String, String>{
          'content-type':'application/json; charset=UTF-8'
        },
      );

      if (response.statusCode >= 200 && response.statusCode <= 299){
        final List<dynamic> jsonData = json.decode(response.body);
        data = jsonData.map((json) => User.fromJson(json)).toList();
      }
    } 
    catch (e) {
      return dummy;
    }
    return data;
  }

  Future<http.Response> updateUser(
    {required int userId, required User user}) async{
    
    if(Platform.isAndroid || Platform.isIOS){
      baseUri = uriMobile;  
    }
    else if(Platform.isWindows){
      baseUri = uriDesktop;
    }

    final uri = Uri.parse("$baseUri/$userId");
    late http.Response response;

    try {
        response = await http.put(
          uri,
          headers: <String, String>{
            'content-type':'application/json; charset=UTF-8'
          },
          body: json.encode(user),
        );
      } 
      catch (e) {
        return response;
      }
      return response;
      
    }

  Future<http.Response> addUser({required User user}) async{
    
    if(Platform.isAndroid || Platform.isIOS){
      baseUri = uriMobile;  
    }
    else if(Platform.isWindows){
      baseUri = uriDesktop;
    }

    final uri = Uri.parse(baseUri);
    late http.Response response;

    try {
        response = await http.post(
          uri,
          headers: <String, String>{
            'content-type':'application/json; charset=UTF-8'
          },
          body: json.encode(user),
        );
      } 
      catch (e) {
        return response;
      }
      return response;
      
    }

  Future<http.Response> deleteUser({required int userId}) async{
    
    if(Platform.isAndroid || Platform.isIOS){
      baseUri = uriMobile;  
    }
    else if(Platform.isWindows){
      baseUri = uriDesktop;
    }
    final uri = Uri.parse("$baseUri/$userId");
    late http.Response response;

    try {
        response = await http.delete(
          uri,
          headers: <String, String>{
            'content-type':'application/json; charset=UTF-8'
          },
        );
      } 
      catch (e) {
        return response;
      }
      return response;
      
    }
  Future<User> getUserById({required int userId}) async{
    
    if(Platform.isAndroid || Platform.isIOS){
      baseUri = uriMobile;  
    }
    else if(Platform.isWindows){
      baseUri = uriDesktop;
    }

    final uri = Uri.parse("$baseUri/$userId");
    late http.Response response;
    User? user;

    try {
        response = await http.get(
          uri,
          headers: <String, String>{
            'content-type':'application/json; charset=UTF-8'
          },
        );

        if (response.statusCode >= 200 && response.statusCode <= 299){
        final Map<String, dynamic> jsonData = json.decode(response.body);
        user = User.fromJson(jsonData);
        }
      } 
      catch (e) {
        return user!;
      }
      return user!;
      
    }
}

  