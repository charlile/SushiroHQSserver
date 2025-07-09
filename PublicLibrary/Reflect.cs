using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Reflection;
namespace PublicLibrary
{
    public class Reflect
    {
        #region 映射

        #region 映射无参函数
        /// <summary>
        ///映射无参函数
        /// </summary>
        /// <param name="FuncName">函数名称</param>
        /// <param name="AssemName">程序集名称</param>
        /// <param name="ClassName">类型名称</param>
        public static void CallFunction(string FuncName, string AssemName, string ClassName)
        {
            Assembly Asm = Assembly.Load(AssemName);
            Type type = Asm.GetType(AssemName + "." + ClassName);
            object obj = Activator.CreateInstance(type);
            MethodInfo Method = type.GetMethod(FuncName);
            Method.Invoke(obj, null);
        }
        #endregion


        #region 映射有参函数
        /// <summary>
        /// 映射有参函数
        /// </summary>
        /// <param name="AssemName">程序集名称</param>
        /// <param name="ClassName">类名</param>
        /// <param name="parameters">参数列表</param>
        public static void CallFunction(string AssemName, string ClassName, string FunctionName, params object[] parameters)
        {
            //获取程序集

            Assembly Asm = GetAssembly(AssemName);
            //获取类型信息
            Type type = Asm.GetType(AssemName + "." + ClassName);
            //创建对象
            object Obj = Activator.CreateInstance(type);
            //调用
            MethodInfo func = GetMethodByName(FunctionName, type);
            //唤起函数
            if (func != null)
            {
                _Invoke(Obj, func, parameters);
            }
        }
        #endregion

        #region 映射WebService有参函数
        /// <summary>
        /// 映射有参函数
        /// </summary>
        /// <param name="AssemName">程序集名称</param>
        /// <param name="ClassName">类名</param>
        /// <param name="parameters">参数列表</param>
        public static object CallWebFunction(string AssemName, string ClassName, string FunctionName, params object[] parameters)
        {
            //获取程序集
            object objResult = null;
            Assembly Asm = GetAssembly(AssemName);
            //获取类型信息
            Type type = Asm.GetType(AssemName + "." + ClassName);
            //创建对象
            object Obj = Activator.CreateInstance(type);
            //调用
            MethodInfo func = GetMethodByName(FunctionName, type);
            //唤起函数
            if (func != null)
            {
                objResult = _InvokeX(Obj, func, parameters);
            }
            
            return objResult;
        }
        #endregion


        #region 创建程序集的方法
        /// <summary>
        /// 创建程序集的方法
        /// </summary>
        /// <param name="AssemblyName">程序集名称</param>
        /// <returns>返回程序集</returns>
        public static Assembly GetAssembly(string AssemblyName)
        {
            //获取程序集



            Assembly Asm = Assembly.Load(AssemblyName);
            return Asm;
        }
        #endregion

        #region 获取程序集的方法二



        /// <summary>
        /// 获取程序集的方法二
        /// </summary>
        /// <param name="AssemblyName"></param>
        /// <returns></returns>
        public static Assembly LoadAssemblyFormFile(string AssemblyName)
        {
            Assembly Asm = Assembly.LoadFrom(AssemblyName + ".dll");
            return Asm;
        }
        #endregion

        #region 返回类型
        /// <summary>
        ///返回类型 
        /// </summary>
        /// <param name="AssemClassName">类型名，包含程序集合</param>
        /// <returns></returns>
        public static Type ReturnType(string AssemName, string ClassName)
        {
            //组件类型
            string strType = AssemName + "." + ClassName;
            return GetAssembly(AssemName).GetType(strType);
        }
        #endregion

        #region 根据程序集，返回类型
        /// <summary>
        ///根据程序集，返回类型 
        /// </summary>
        /// <param name="Asm">程序集</param>
        /// <returns></returns>
        public static Type GetTypeByAssembly(Assembly Asm, string TypeName)
        {
            return Asm.GetType(Asm.GetName() + "." + TypeName);
        }
        #endregion

        #region 获取类型的单个方法



        /// <summary>
        /// 根据方法名，返回方法
        /// </summary>
        /// <param name="MethodName">函数名称</param>
        /// <param name="type">类型</param>
        /// <returns></returns>
        public static MethodInfo GetMethodByName(string MethodName, Type type)
        {
            return type.GetMethod(MethodName);
        }
        #endregion

        #region 获取对象的方法集合



        /// <summary>
        /// 获取类型的方法集合



        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static MethodInfo[] GetAllMethod(Type type)
        {
            MethodInfo[] Methods = type.GetMethods();
            return Methods;
        }
        #endregion

        #region 唤起函数
        /// <summary>
        /// 唤起函数
        /// </summary>
        /// <param name="Obj">对象</param>
        /// <param name="parameters">参数</param>
        public static void _Invoke(object Obj, MethodInfo Method, params object[] parameters)
        {
            Method.Invoke(Obj, parameters);
        }
        #endregion

        #region 唤起函数
        /// <summary>
        /// 唤起函数
        /// </summary>
        /// <param name="Obj">对象</param>
        /// <param name="parameters">参数</param>
        public static object _InvokeX(object Obj, MethodInfo Method, params object[] parameters)
        {
            return Method.Invoke(Obj, parameters);
        }
        #endregion

        #region 获取属性集合



        /// <summary>
        ///获取属性集合 
        /// </summary>
        /// <param name="type"></param>
        /// <returns></returns>
        public static PropertyInfo[] GetPropertyInfors(Type type)
        {
            PropertyInfo[] propertys = type.GetProperties();
            return propertys;
        }
        #endregion

        #region 获取单个属性



        /// <summary>
        ///根据属性名称，获取属性 
        /// </summary>
        /// <param name="type"></param>
        /// <param name="Name"></param>
        /// <returns></returns>
        public static PropertyInfo GetPropertyByName(Type type, string Name)
        {
            PropertyInfo proper = type.GetProperty(Name);
            return proper;
        }
        #endregion

        #region 获取属性值



        /// <summary>
        /// 获取属性值



        /// </summary>
        /// <param name="obj">对象</param>
        /// <param name="ProperType">属性</param>
        /// <param name="index">索引</param>
        /// <returns></returns>
        public static object GetValueByName(object obj, PropertyInfo ProperType, params object[] index)
        {
            object Obj = ProperType.GetValue(obj, index);
            return Obj;
        }
        #endregion

        #region 创建对象的方法




        #region 根据类型，创建该类型的一个实例



        /// <summary>
        ///根据类型，创建该类型的一个实例 
        /// </summary>
        /// <param name="type">类型---></param>
        /// <returns></returns>
        public static object CreateObject(Type type)
        {
            object Obj = Activator.CreateInstance(type);
            return Obj;
        }
        #endregion

        #region 根据程序集和类型名称，创建实例



        /// <summary>
        /// 根据程序集和类型名称，创建实例



        /// </summary>
        /// <param name="AssemName">程序集名称</param>
        /// <param name="TypeName">类型名称</param>
        /// <returns></returns>
        public static object CreateObject(string AssemName, string TypeName)
        {
            Assembly asm = GetAssembly(AssemName);
            object obj = asm.CreateInstance(TypeName);
            return obj;
        }
        #endregion

        #region 根据类型、方法等创建委托
        /// <summary>
        /// 根据类型、方法等创建委托
        /// </summary>
        /// <param name="type">类型</param>
        /// <param name="Method">方法</param>
        /// <returns></returns>
        public static Delegate CreateDelete(Type type, MethodInfo Method)
        {
            return Action.CreateDelegate(type, Method);
        }
        #endregion

        #region 创建对象<泛型>
        /// <summary>
        /// 创建对象<泛型>
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static T CreateObject<T>()
        {
            return Activator.CreateInstance<T>();
        }
        #endregion

        #endregion

        #region 根据对象，获取类型，唤起函数
        /// <summary>
        ///根据对象，获取类型，唤起函数 
        /// </summary>
        /// <param name="obj">对象</param>
        /// <param name="FunctionName">函数名称</param>
        public static void CallFunction(object obj, string FunctionName)
        {
            Type type = obj.GetType();
            MethodInfo Method = type.GetMethod(FunctionName);
            _Invoke(obj, Method, null);
        }
        #endregion

        #region 根据对象，获取类型，唤起函数
        /// <summary>
        ///根据对象，获取类型，唤起函数 
        /// </summary>
        /// <param name="obj">对象</param>
        /// <param name="FunctionName">函数名称</param>
        public static void CallFunction(object obj, string FunctionName, params object[] paremters)
        {
            Type type = obj.GetType();
            MethodInfo Method = type.GetMethod(FunctionName);
            _Invoke(obj, Method, paremters);
        }
        #endregion

        #region 获取对象的所有属性



        /// <summary>
        ///获取对象的所有属性 
        /// </summary>
        /// <param name="obj">对象=></param>
        /// <returns></returns>
        public static PropertyInfo[] GetProperTypeByObject(object obj)
        {
            Type type = obj.GetType();
            return type.GetProperties();
        }
        #endregion

        #region 获取对象属性



        /// <summary>
        ///获取对象属性 
        /// </summary>
        /// <param name="obj">对象</param>
        /// <param name="PropertyName">属性名称</param>
        /// <returns></returns>
        public static PropertyInfo GetPropertyInforByName(object obj, string PropertyName)
        {
            return obj.GetType().GetProperty(PropertyName);
        }
        #endregion

        #endregion
    }
}
