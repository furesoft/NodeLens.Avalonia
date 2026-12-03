<?xml version="1.0" encoding="utf-8"?>
<model formatVersion="1" id="947a463e-b80d-477b-aa47-24a96c69e6ce" name="customer-api">
  <nodes>
    <node id="f83e1f4d-ad8a-4216-aceb-d87375ea5361" concept="HTTPFlow.ApiCollection" name="Customer API">
      <properties>
        <name>Customer API</name>
      </properties>
      <children role="requests">
            <node id="299c73c0-9aa3-480c-a880-d48bcc17cc98" concept="HTTPFlow.Request" name="Login">
              <properties>
                <name>Login</name>
                <method>POST</method>
                <url>https://httpbin.org/anything/login</url>
              </properties>
              <children role="headers">
                        <node id="a5a9d05a-c896-4b68-ad92-47aec84f9b12" concept="HTTPFlow.TextHeader" name="Content-Type">
                          <properties>
                            <name>Content-Type</name>
                            <value>application/json</value>
                          </properties>
                        </node>
              </children>
              <children role="body">
                        <node id="24f652d9-529b-40df-be7a-8c43722b7090" concept="HTTPFlow.JsonBody" name="body">
                          <properties>
                            <value>{
  &quot;username&quot;: &quot;projectional-demo&quot;
}</value>
                          </properties>
                        </node>
              </children>
              <children role="assertions">
                        <node id="6706c0b1-1964-4ec4-8544-c379eec9bfa1" concept="HTTPFlow.Assertion" name="status">
                          <properties>
                            <type>Status</type>
                            <status>OK</status>
                            <value>text</value>
                          </properties>
                        </node>
                        <node id="4ec62bbf-b539-45f6-a382-7f265ea93c35" concept="HTTPFlow.Assertion" name="contains">
                          <properties>
                            <type>Contains</type>
                            <status>OK</status>
                            <value>projectional-demo</value>
                          </properties>
                        </node>
              </children>
              <children role="exports">
                        <node id="dec49253-2966-4120-ba09-6771f5e8770c" concept="HTTPFlow.VariableExport" name="token">
                          <properties>
                            <name>token</name>
                            <jsonPath>$.json.username</jsonPath>
                          </properties>
                        </node>
              </children>
            </node>
            <node id="4a3f755b-6c26-4e5a-9180-f2e7d2435d3c" concept="HTTPFlow.Request" name="GetCustomers">
              <properties>
                <name>GetCustomers</name>
                <method>GET</method>
                <url>https://httpbin.org/anything/customers</url>
              </properties>
              <children role="headers">
                        <node id="241db6f9-aad3-4b38-8149-a96b6d8c9966" concept="HTTPFlow.VariableHeader" name="Authorization">
                          <properties>
                            <name>Authorization</name>
                            <prefix>Bearer </prefix>
                          </properties>
                          <references role="variable" target="dec49253-2966-4120-ba09-6771f5e8770c" />
                        </node>
              </children>
              <children role="assertions">
                        <node id="fa9470cf-59aa-4e9a-b77e-1b9540d0b7fd" concept="HTTPFlow.Assertion" name="status">
                          <properties>
                            <type>Status</type>
                            <status>Created</status>
                            <value>text</value>
                          </properties>
                        </node>
                        <node id="c1815eb7-d27b-4cf2-b350-e790c2f0098e" concept="HTTPFlow.Assertion" name="contains">
                          <properties>
                            <type>Contains</type>
                            <status>OK</status>
                            <value>customers</value>
                          </properties>
                        </node>
              </children>
            </node>
      </children>
    </node>
  </nodes>
</model>
