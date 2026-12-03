<?xml version="1.0" encoding="utf-8"?>
<model formatVersion="1" id="8e7db070-1811-45bf-b44a-1fd85be36aa7" name="HTTPFlow.Request">
  <nodes>
    <node id="5b021fc0-0789-4b74-b364-084e1acbb86c" concept="Structure.Concept" name="HTTPFlow.Request">
      <properties>
        <key>HTTPFlow.Request</key>
        <isAbstract>false</isAbstract>
        <isInterface>false</isInterface>
        <isRoot>true</isRoot>
        <alias></alias>
        <isOfferedInCompletion>true</isOfferedInCompletion>
        <description>One HTTP request, its headers, optional JSON body, expected response and exported variables.</description>
        <nameSlot>name</nameSlot>
        <collapseSlot></collapseSlot>
      </properties>
      <children role="implements">
        <node id="ab93c84b-a0c0-4c91-922a-53103d66e0d1" concept="Structure.SuperType" name="Framework.Named">
          <properties>
            <conceptKey>Framework.Named</conceptKey>
          </properties>
        </node>
      </children>
      <children role="properties">
        <node id="98a237b3-9e7f-4832-9057-3262fefb02e7" concept="Structure.PropertyDecl" name="name">
          <properties>
            <name>name</name>
            <typeName>string</typeName>
            <defaultValue>Request</defaultValue>
            <description></description>
            <showDescriptionWhenFilled>false</showDescriptionWhenFilled>
          </properties>
        </node>
        <node id="b86b7977-e641-4e58-b8c9-8e935abb4d1a" concept="Structure.PropertyDecl" name="method">
          <properties>
            <name>method</name>
            <typeName>HTTPFlow.Method</typeName>
            <defaultValue>GET</defaultValue>
            <description></description>
            <showDescriptionWhenFilled>false</showDescriptionWhenFilled>
          </properties>
        </node>
        <node id="b4828a65-3ef2-45d0-b7b3-23afca708307" concept="Structure.PropertyDecl" name="url">
          <properties>
            <name>url</name>
            <typeName>string</typeName>
            <defaultValue>/path</defaultValue>
            <description></description>
            <showDescriptionWhenFilled>false</showDescriptionWhenFilled>
          </properties>
        </node>
      </children>
      <children role="children">
        <node id="8309f0d9-8007-48f7-bc83-1ac445f175f5" concept="Structure.ChildDecl" name="headers">
          <properties>
            <name>headers</name>
            <childConceptKey>HTTPFlow.Header</childConceptKey>
            <cardinality>0..n</cardinality>
          </properties>
        </node>
        <node id="09ee0616-a19a-4a46-96d4-92fc3140fbf1" concept="Structure.ChildDecl" name="body">
          <properties>
            <name>body</name>
            <childConceptKey>HTTPFlow.JsonBody</childConceptKey>
            <cardinality>0..1</cardinality>
          </properties>
        </node>
        <node id="62c0eab6-3986-4519-9802-d1439fb567fb" concept="Structure.ChildDecl" name="assertions">
          <properties>
            <name>assertions</name>
            <childConceptKey>HTTPFlow.Assertion</childConceptKey>
            <cardinality>0..n</cardinality>
          </properties>
        </node>
        <node id="2e33eb44-c77f-448b-b11b-219872363b6d" concept="Structure.ChildDecl" name="exports">
          <properties>
            <name>exports</name>
            <childConceptKey>HTTPFlow.VariableExport</childConceptKey>
            <cardinality>0..n</cardinality>
          </properties>
        </node>
      </children>
    </node>
  </nodes>
</model>